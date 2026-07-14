using System;

namespace PdfManagement.Application.DTOs
{
    public record WorkspaceDto(
        Guid Id,
        string Name,
        string Description,
        DateTime CreatedAt,
        Guid OwnerId
    );

    public record CreateWorkspaceDto(
        string Name,
        string Description
    );

    public record UpdateWorkspaceDto(
        string Name,
        string Description
    );
}
