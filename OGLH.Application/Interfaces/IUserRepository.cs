using OGLH.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace OGLH.Application.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByEmailAsync(string email);
        Task SaveChangesAsync();
    }
}
