using PdfManagement.Application.Services.Authentication;

namespace PdfManagement.Application.Services.Authentication
{
    public interface IAuthService
    {
        Task<AuthenticationResult> Register(string username, string email, string password);
        Task<AuthenticationResult> Login(string email, string password);
    }
}
