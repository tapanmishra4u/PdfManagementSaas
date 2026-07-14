using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PdfManagement.Application.Common.Interfaces;
using PdfManagement.Application.DTOs;
using PdfManagement.Domain.Entities;
using PdfManagement.Domain.Interfaces;

namespace PdfManagement.Application.Services.Workspaces
{
    public class WorkspaceService : IWorkspaceService
    {
        private readonly IWorkspaceRepository _workspaceRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuditService _auditService;

        public WorkspaceService(
            IWorkspaceRepository workspaceRepository,
            IUserRepository userRepository,
            IAuditService auditService)
        {
            _workspaceRepository = workspaceRepository;
            _userRepository = userRepository;
            _auditService = auditService;
        }

        public async Task<WorkspaceDto> CreateWorkspaceAsync(Guid userId, CreateWorkspaceDto dto)
        {
            var workspace = new Workspace
            {
                Name = dto.Name,
                Description = dto.Description,
                OwnerId = userId
            };

            await _workspaceRepository.AddAsync(workspace);

            await _auditService.LogActionAsync(userId, "CREATE_WORKSPACE", "Workspace", workspace.Id.ToString(), $"Created workspace: {workspace.Name}");

            return MapToDto(workspace);
        }

        public async Task<IEnumerable<WorkspaceDto>> GetUserWorkspacesAsync(Guid userId)
        {
            var workspaces = await _workspaceRepository.GetAllByUserIdAsync(userId);
            return workspaces.Select(MapToDto);
        }

        public async Task<WorkspaceDto?> GetWorkspaceByIdAsync(Guid id)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(id);
            return workspace == null ? null : MapToDto(workspace);
        }

        public async Task<WorkspaceDto> UpdateWorkspaceAsync(Guid id, UpdateWorkspaceDto dto)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(id);
            if (workspace == null)
            {
                throw new KeyNotFoundException("Workspace not found");
            }

            workspace.Name = dto.Name;
            workspace.Description = dto.Description;

            await _workspaceRepository.UpdateAsync(workspace);

            return MapToDto(workspace);
        }

        public async Task DeleteWorkspaceAsync(Guid id)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(id);
            if (workspace == null)
            {
                throw new KeyNotFoundException("Workspace not found");
            }

            await _workspaceRepository.DeleteAsync(workspace);
            
            await _auditService.LogActionAsync(workspace.OwnerId, "DELETE_WORKSPACE", "Workspace", id.ToString(), $"Deleted workspace: {workspace.Name}");
        }

        public async Task AddMemberAsync(Guid workspaceId, Guid ownerId, AddMemberDto dto)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(workspaceId);
            if (workspace == null) throw new KeyNotFoundException("Workspace not found");

            if (workspace.OwnerId != ownerId)
            {
                throw new UnauthorizedAccessException("Only the workspace owner can add members");
            }

            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null) throw new KeyNotFoundException("User with this email not found");

            if (user.Id == ownerId) throw new InvalidOperationException("Owner is already a member");

            var members = await _workspaceRepository.GetMembersAsync(workspaceId);
            if (members.Any(m => m.UserId == user.Id))
            {
                throw new InvalidOperationException("User is already a member of this workspace");
            }

            var member = new WorkspaceMember
            {
                WorkspaceId = workspaceId,
                UserId = user.Id,
                Role = dto.Role
            };

            await _workspaceRepository.AddMemberAsync(member);

            await _auditService.LogActionAsync(ownerId, "ADD_WORKSPACE_MEMBER", "Workspace", workspaceId.ToString(), $"Added member {dto.Email} with role {dto.Role}");
        }

        public async Task RemoveMemberAsync(Guid workspaceId, Guid ownerId, Guid userId)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(workspaceId);
            if (workspace == null) throw new KeyNotFoundException("Workspace not found");

            if (workspace.OwnerId != ownerId)
            {
                throw new UnauthorizedAccessException("Only the workspace owner can remove members");
            }

            var members = await _workspaceRepository.GetMembersAsync(workspaceId);
            var member = members.FirstOrDefault(m => m.UserId == userId);
            
            if (member == null) throw new KeyNotFoundException("User is not a member of this workspace");

            await _workspaceRepository.RemoveMemberAsync(member);
        }

        public async Task<IEnumerable<WorkspaceMemberDto>> GetMembersAsync(Guid workspaceId, Guid userId)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(workspaceId);
            if (workspace == null) throw new KeyNotFoundException("Workspace not found");

            var members = await _workspaceRepository.GetMembersAsync(workspaceId);
            
            // Check if requesting user is owner or member
            if (workspace.OwnerId != userId && !members.Any(m => m.UserId == userId))
            {
                throw new UnauthorizedAccessException("You don't have access to this workspace's member list");
            }

            return members.Select(m => new WorkspaceMemberDto(
                m.UserId,
                m.User?.Username ?? "Unknown",
                m.User?.Email ?? "Unknown",
                m.Role,
                m.JoinedAt
            ));
        }

        private static WorkspaceDto MapToDto(Workspace workspace)
        {
            return new WorkspaceDto(
                workspace.Id,
                workspace.Name,
                workspace.Description,
                workspace.CreatedAt,
                workspace.OwnerId
            );
        }
    }
}
