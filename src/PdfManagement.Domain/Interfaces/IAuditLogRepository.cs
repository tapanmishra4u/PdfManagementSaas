using System.Collections.Generic;
using System.Threading.Tasks;
using PdfManagement.Domain.Entities;

namespace PdfManagement.Domain.Interfaces
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log);
        Task<IEnumerable<AuditLog>> GetRecentLogsAsync(int count);
        Task<IEnumerable<AuditLog>> GetLogsByUserIdAsync(Guid userId);
    }
}
