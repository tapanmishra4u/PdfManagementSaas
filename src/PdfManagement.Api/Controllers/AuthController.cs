using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using PdfManagement.Application.Common.Models;
using PdfManagement.Application.Services.Authentication;
using PdfManagement.Domain.Entities;

namespace PdfManagement.Api.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var authResult = await _authService.Register(request.Username, request.Email, request.Password);
            var response = new AuthResponse(authResult.User.Id, authResult.User.Email, authResult.User.Username, authResult.Token);
            return Ok(ApiResponse<AuthResponse>.SuccessResponse(response, "Registration successful"));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var authResult = await _authService.Login(request.Email, request.Password);
            var response = new AuthResponse(authResult.User.Id, authResult.User.Email, authResult.User.Username, authResult.Token);
            return Ok(ApiResponse<AuthResponse>.SuccessResponse(response, "Login successful"));
        }
    }

    public record RegisterRequest(string Username, string Email, string Password);
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(Guid Id, string Email, string Username, string Token);
}
