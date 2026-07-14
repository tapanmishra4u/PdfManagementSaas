using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using PdfManagement.Domain.Interfaces;

namespace PdfManagement.Api.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string ApiKeyHeaderName = "X-Api-Key";

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey) && !string.IsNullOrWhiteSpace(extractedApiKey))
            {
                var userRepository = context.RequestServices.GetRequiredService<IUserRepository>();
                var user = await userRepository.GetByApiKeyAsync(extractedApiKey!);

                if (user != null)
                {
                    var claims = new[]
                    {
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Username),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role.ToString())
                    };

                    var identity = new System.Security.Claims.ClaimsIdentity(claims, "ApiKey");
                    context.User = new System.Security.Claims.ClaimsPrincipal(identity);
                }
            }

            await _next(context);
        }
    }
}
