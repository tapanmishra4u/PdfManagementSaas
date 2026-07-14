using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PdfManagement.Application.Common.Models;
using PdfManagement.Application.DTOs;
using PdfManagement.Application.Services.Workspaces;

namespace PdfManagement.Api.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class WorkspacesController : ControllerBase
    {
        private readonly IWorkspaceService _workspaceService;

        public WorkspacesController(IWorkspaceService workspaceService)
        {
            _workspaceService = workspaceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserWorkspaces()
        {
            var userId = GetCurrentUserId();
            var workspaces = await _workspaceService.GetUserWorkspacesAsync(userId);
            return Ok(ApiResponse<IEnumerable<WorkspaceDto>>.SuccessResponse(workspaces));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkspaceById(Guid id)
        {
            var workspace = await _workspaceService.GetWorkspaceByIdAsync(id);
            if (workspace == null)
            {
                return NotFound();
            }
            return Ok(ApiResponse<WorkspaceDto>.SuccessResponse(workspace));
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkspace(CreateWorkspaceDto dto)
        {
            var userId = GetCurrentUserId();
            var workspace = await _workspaceService.CreateWorkspaceAsync(userId, dto);
            return CreatedAtAction(nameof(GetWorkspaceById), new { id = workspace.Id }, ApiResponse<WorkspaceDto>.SuccessResponse(workspace, "Workspace created successfully"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkspace(Guid id, UpdateWorkspaceDto dto)
        {
            var workspace = await _workspaceService.UpdateWorkspaceAsync(id, dto);
            return Ok(ApiResponse<WorkspaceDto>.SuccessResponse(workspace, "Workspace updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkspace(Guid id)
        {
            await _workspaceService.DeleteWorkspaceAsync(id);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Workspace deleted successfully"));
        }

        // Member Management Endpoints
        [HttpGet("{id}/members")]
        public async Task<IActionResult> GetMembers(Guid id)
        {
            var userId = GetCurrentUserId();
            var members = await _workspaceService.GetMembersAsync(id, userId);
            return Ok(ApiResponse<IEnumerable<WorkspaceMemberDto>>.SuccessResponse(members));
        }

        [HttpPost("{id}/members")]
        public async Task<IActionResult> AddMember(Guid id, AddMemberDto dto)
        {
            var userId = GetCurrentUserId();
            await _workspaceService.AddMemberAsync(id, userId, dto);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Member added successfully"));
        }

        [HttpDelete("{id}/members/{memberId}")]
        public async Task<IActionResult> RemoveMember(Guid id, Guid memberId)
        {
            var userId = GetCurrentUserId();
            await _workspaceService.RemoveMemberAsync(id, userId, memberId);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Member removed successfully"));
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new UnauthorizedAccessException("User ID not found in token");
            }
            return Guid.Parse(userIdClaim);
        }
    }
}
