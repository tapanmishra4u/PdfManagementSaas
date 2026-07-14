using System;
using System.Threading.Tasks;
using PdfManagement.Application.Common.Interfaces;
using PdfManagement.Domain.Entities;
using PdfManagement.Domain.Interfaces;

namespace PdfManagement.Application.Services.Authentication
{
    public class AuthService : IAuthService
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(
            IJwtTokenGenerator jwtTokenGenerator,
            IUserRepository userRepository,
            IPasswordHasher passwordHasher)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthenticationResult> Register(string username, string email, string password)
        {
            // Check if user exists
            if (await _userRepository.GetByEmailAsync(email) is not null)
            {
                throw new InvalidOperationException("User with this email already exists.");
            }

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = _passwordHasher.HashPassword(password),
                ApiKey = Guid.NewGuid().ToString()
            };

            await _userRepository.AddAsync(user);

            var token = _jwtTokenGenerator.GenerateToken(user);

            return new AuthenticationResult(user, token);
        }

        public async Task<AuthenticationResult> Login(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            if (user is null || !_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var token = _jwtTokenGenerator.GenerateToken(user);

            return new AuthenticationResult(user, token);
        }
    }
}
