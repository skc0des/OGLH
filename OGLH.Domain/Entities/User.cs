using OGLH.Domain.ValueObjects;
using System;
using System.Reflection.Metadata;
using System.Security.Cryptography;

namespace OGLH.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Username { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public string PasswordSalt { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        // For ORM
        private User() { }

        public User(string username, string email, string passwordHash, string passwordSalt)
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
        }

        public void SetPassword(string passwordHash, string passwordSalt)
        {
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
        }
    }
// Need to adjust repository methods to handle Email VO(GetByEmailAsync, AddAsync).

// Need to update DTO mapping(Email.Value) when sending responses.

// Slight learning curve and refactoring, but improves long-term maintainability.

    //public class User
    //{
    //    public Guid Id { get; private set; } = Guid.NewGuid();
    //    public string Username { get; private set; } = null!;
    //    public Email Email { get; private set; } = null!;  // <-- Email VO
    //    public string PasswordHash { get; private set; } = null!;
    //    public string PasswordSalt { get; private set; } = null!;

    //    public User(string username, string email, string passwordHash, string passwordSalt)
    //    {
    //        Username = username;
    //        Email = new Email(email); // <-- wraps string into VO
    //        PasswordHash = passwordHash;
    //        PasswordSalt = passwordSalt;
    //    }
    //}
}
