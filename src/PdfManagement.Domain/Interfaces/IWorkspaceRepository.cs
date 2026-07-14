using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PdfManagement.Domain.Entities;

namespace PdfManagement.Domain.Interfaces
{
    public interface IWorkspaceRepository
    {
        Task<Workspace?> GetByIdAsync(Guid id);
        Task<IEnumerable<Workspace>> GetAllByUserIdAsync(Guid userId); // Should include joined workspaces
        Task AddAsync(Workspace workspace);
        Task UpdateAsync(Workspace workspace);
        Task DeleteAsync(Workspace workspace);

        // Member management
        Task AddMemberAsync(WorkspaceMember member);
        Task RemoveMemberAsync(WorkspaceMember member);
        Task<IEnumerable<WorkspaceMember>> GetMembersAsync(Guid workspaceId);
    }
}
