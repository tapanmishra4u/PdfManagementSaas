using System;

namespace PdfManagement.Application.DTOs
{
    public record UserDto(
        Guid Id,
        string Username,
        string Email,
        string ApiKey
    );

    public record UpdateUserDto(
        string Username,
        string Email
    );

    public record ChangePasswordDto(
        string CurrentPassword,
        string NewPassword
    );
}
