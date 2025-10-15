using OGLH.Application.DTOs;
using System.Threading.Tasks;

namespace OGLH.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterAsync(UserRegisterDto dto);
        Task<UserResponseDto> LoginAsync(UserLoginDto dto);
    }
}
