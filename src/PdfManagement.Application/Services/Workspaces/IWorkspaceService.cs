using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PdfManagement.Application.DTOs;

namespace PdfManagement.Application.Services.Workspaces
{
    public interface IWorkspaceService
    {
        Task<WorkspaceDto> CreateWorkspaceAsync(Guid userId, CreateWorkspaceDto dto);
        Task<IEnumerable<WorkspaceDto>> GetUserWorkspacesAsync(Guid userId);
        Task<WorkspaceDto?> GetWorkspaceByIdAsync(Guid id);
        Task<WorkspaceDto> UpdateWorkspaceAsync(Guid id, UpdateWorkspaceDto dto);
        Task DeleteWorkspaceAsync(Guid id);

        // Workspace Sharing
        Task AddMemberAsync(Guid workspaceId, Guid ownerId, AddMemberDto dto);
        Task RemoveMemberAsync(Guid workspaceId, Guid ownerId, Guid userId);
        Task<IEnumerable<WorkspaceMemberDto>> GetMembersAsync(Guid workspaceId, Guid userId);
    }
}
