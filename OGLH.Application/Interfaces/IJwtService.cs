using OGLH.Domain.Entities;

namespace OGLH.Application.Interfaces
{
    public interface IJwtService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateToken(User user);
    }
}
