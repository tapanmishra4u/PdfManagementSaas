using System.Collections.Generic;
using System.Threading.Tasks;
using PdfManagement.Application.Common.Models;
using PdfManagement.Application.DTOs;

namespace PdfManagement.Application.Services.Pdfs
{
    public interface IPdfService
    {
        Task<PdfDocumentDto> UploadPdfAsync(Guid userId, UploadPdfDto dto);
        Task<IEnumerable<PdfDocumentDto>> GetWorkspacePdfsAsync(Guid workspaceId);
        Task<PagedResult<PdfDocumentDto>> GetPagedWorkspacePdfsAsync(Guid workspaceId, int page, int pageSize);
        Task<PdfDocumentDto?> GetPdfByIdAsync(Guid id);
        Task<byte[]> DownloadPdfAsync(Guid id);
        Task DeletePdfAsync(Guid id);
    }
}
