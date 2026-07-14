using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PdfManagement.Domain.Entities;

namespace PdfManagement.Domain.Interfaces
{
    public interface IPdfRepository
    {
        Task<PdfDocument?> GetByIdAsync(Guid id);
        Task<IEnumerable<PdfDocument>> GetAllByWorkspaceIdAsync(Guid workspaceId);
        Task<(IEnumerable<PdfDocument> Items, int TotalCount)> GetPagedByWorkspaceIdAsync(Guid workspaceId, int page, int pageSize);
        Task AddAsync(PdfDocument pdfDocument);
        Task DeleteAsync(PdfDocument pdfDocument);
        Task UpdateAsync(PdfDocument pdfDocument);
    }
}
