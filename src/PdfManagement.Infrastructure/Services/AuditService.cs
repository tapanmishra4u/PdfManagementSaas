using System;
using System.Threading.Tasks;
using PdfManagement.Application.Common.Interfaces;
using PdfManagement.Domain.Entities;
using PdfManagement.Domain.Interfaces;

namespace PdfManagement.Infrastructure.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogActionAsync(Guid? userId, string action, string resource, string resourceId, string details, string ipAddress = "")
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = action,
                Resource = resource,
                ResourceId = resourceId,
                Details = details,
                IpAddress = ipAddress,
                Timestamp = DateTime.UtcNow
            };

            await _auditLogRepository.AddAsync(log);
        }
    }
}
