using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PdfManagement.Application.Services.Authentication;
using PdfManagement.Application.Services.PdfManipulation;
using PdfManagement.Application.Services.Pdfs;
using PdfManagement.Application.Services.Workspaces;

namespace PdfManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IWorkspaceService, WorkspaceService>();
            services.AddScoped<IPdfService, PdfService>();

            // Add FluentValidation
            services.AddValidatorsFromAssemblyContaining<IAuthService>();

            return services;
        }
    }
}
