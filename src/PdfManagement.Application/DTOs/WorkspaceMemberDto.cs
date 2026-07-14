using System;
using PdfManagement.Domain.Enums;

namespace PdfManagement.Application.DTOs
{
    public record AddMemberDto(
        string Email,
        WorkspaceRole Role
    );

    public record WorkspaceMemberDto(
        Guid UserId,
        string Username,
        string Email,
        WorkspaceRole Role,
        DateTime JoinedAt
    );
}
