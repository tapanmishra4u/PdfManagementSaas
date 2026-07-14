using System;
using System.Threading.Tasks;

namespace PdfManagement.Application.Common.Interfaces
{
    public interface IAuditService
    {
        Task LogActionAsync(Guid? userId, string action, string resource, string resourceId, string details, string ipAddress = "");
    }
}
