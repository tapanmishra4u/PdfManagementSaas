using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PdfManagement.Application.Common.Authentication;
using PdfManagement.Application.Common.Interfaces;
using PdfManagement.Application.Services.PdfManipulation;
using PdfManagement.Application.Services.Users;
using PdfManagement.Domain.Interfaces;
using PdfManagement.Infrastructure.Authentication;
using PdfManagement.Infrastructure.Persistence;
using PdfManagement.Infrastructure.Repositories;
using PdfManagement.Infrastructure.Security;
using PdfManagement.Infrastructure.Services;
using PdfManagement.Infrastructure.Storage;

namespace PdfManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IPdfManipulationService, PdfManipulationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuditService, AuditService>();

            // Register File Storage Service based on configuration
            services.AddScoped<IFileStorageService>(serviceProvider =>
            {
                var config = serviceProvider.GetRequiredService<IConfiguration>();
                var azureConnectionString = config["FileStorage:AzureBlobConnectionString"];

                // Use Azure Blob Storage if connection string is configured
                if (!string.IsNullOrEmpty(azureConnectionString))
                {
                    return new AzureBlobStorageService(config);
                }

                // Otherwise, use Local File Storage
                return new LocalFileStorageService(config);
            });

            services.AddScoped<IWorkspaceRepository, WorkspaceRepository>();
            services.AddScoped<IPdfRepository, PdfRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();

            return services;
        }
    }
}
