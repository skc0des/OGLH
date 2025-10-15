using OGLH.Application.DTOs;
using OGLH.Application.Interfaces;
using OGLH.Domain.Entities;
using OGLH.Shared.Helpers;
using System;
using System.Threading.Tasks;

namespace OGLH.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IJwtService _jwt;

        public UserService(IUserRepository repo, IJwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<UserResponseDto> RegisterAsync(UserRegisterDto dto)
        {
            // simple business validations (more can be moved to validators)
            var existing = await _repo.GetByEmailAsync(dto.Email.ToLowerInvariant());
            if (existing != null)
                throw new ApplicationException("Email already registered."); // prefer custom exception; keep simple here

            // hash password using shared helper (PBKDF2)
            var (hash, salt) = PasswordHasher.Hash(dto.Password);

            var user = new User(dto.Username.Trim(), dto.Email.ToLowerInvariant().Trim(), hash, salt);
            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();

            var (token, expiresAt) = _jwt.GenerateToken(user);

            return new UserResponseDto
            {
                Username = user.Username,
                Email = user.Email,
                Token = token,
                ExpiresAtUtc = expiresAt
            };
        }

        public async Task<UserResponseDto> LoginAsync(UserLoginDto dto)
        {
            var user = await _repo.GetByEmailAsync(dto.Email.ToLowerInvariant().Trim());
            if (user == null)
                throw new ApplicationException("Invalid credentials.");

            if (!PasswordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt))
                throw new ApplicationException("Invalid credentials.");

            var (token, expiresAt) = _jwt.GenerateToken(user);

            return new UserResponseDto
            {
                Username = user.Username,
                Email = user.Email,
                Token = token,
                ExpiresAtUtc = expiresAt
            };
        }
    }
}
