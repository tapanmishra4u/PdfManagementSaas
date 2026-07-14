using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PdfManagement.Application.Common.Models;
using PdfManagement.Application.DTOs;
using PdfManagement.Application.Services.Users;

namespace PdfManagement.Api.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetCurrentUserId();
            var profile = await _userService.GetByIdAsync(userId);
            
            if (profile == null) return NotFound();

            return Ok(ApiResponse<UserDto>.SuccessResponse(profile));
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile(UpdateUserDto dto)
        {
            var userId = GetCurrentUserId();
            var profile = await _userService.UpdateProfileAsync(userId, dto);
            return Ok(ApiResponse<UserDto>.SuccessResponse(profile, "Profile updated successfully"));
        }

        [HttpPut("me/password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = GetCurrentUserId();
            await _userService.ChangePasswordAsync(userId, dto);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Password changed successfully"));
        }

        [HttpDelete("me")]
        public async Task<IActionResult> DeleteAccount()
        {
            var userId = GetCurrentUserId();
            await _userService.DeleteAccountAsync(userId);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Account deleted successfully"));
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
