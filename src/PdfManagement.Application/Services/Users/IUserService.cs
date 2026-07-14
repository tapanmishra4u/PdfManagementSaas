using System;
using System.Threading.Tasks;
using PdfManagement.Application.DTOs;

namespace PdfManagement.Application.Services.Users
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(Guid userId);
        Task<UserDto> UpdateProfileAsync(Guid userId, UpdateUserDto dto);
        Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto);
        Task DeleteAccountAsync(Guid userId);
    }
}
