using System;
using System.Threading.Tasks;
using PdfManagement.Domain.Entities;

namespace PdfManagement.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByApiKeyAsync(string apiKey);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
    }
}
