using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PdfManagement.Application.Common.Interfaces;
using PdfManagement.Application.Common.Models;
using PdfManagement.Application.DTOs;
using PdfManagement.Domain.Entities;
using PdfManagement.Domain.Interfaces;

namespace PdfManagement.Application.Services.Pdfs
{
    public class PdfService : IPdfService
    {
        private readonly IPdfRepository _pdfRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IWorkspaceRepository _workspaceRepository;
        private readonly IAuditService _auditService;

        public PdfService(
            IPdfRepository pdfRepository,
            IFileStorageService fileStorageService,
            IWorkspaceRepository workspaceRepository,
            IAuditService auditService)
        {
            _pdfRepository = pdfRepository;
            _fileStorageService = fileStorageService;
            _workspaceRepository = workspaceRepository;
            _auditService = auditService;
        }

        public async Task<PdfDocumentDto> UploadPdfAsync(Guid userId, UploadPdfDto dto)
        {
            // Verify workspace exists and user has access
            var workspace = await _workspaceRepository.GetByIdAsync(dto.WorkspaceId);
            if (workspace == null) throw new KeyNotFoundException("Workspace not found");

            var members = await _workspaceRepository.GetMembersAsync(dto.WorkspaceId);
            bool hasAccess = workspace.OwnerId == userId || members.Any(m => m.UserId == userId);

            if (!hasAccess)
            {
                throw new UnauthorizedAccessException("Access denied to this workspace");
            }

            // Save file to storage
            var filePath = await _fileStorageService.SaveFileAsync(
                dto.FileData,
                dto.FileName,
                dto.WorkspaceId.ToString()
            );

            // Create PDF document entity
            var pdfDocument = new PdfDocument
            {
                FileName = dto.FileName,
                FilePath = filePath,
                FileSize = dto.FileData.Length,
                WorkspaceId = dto.WorkspaceId,
                UploadedById = userId
            };

            await _pdfRepository.AddAsync(pdfDocument);

            await _auditService.LogActionAsync(userId, "UPLOAD_PDF", "Pdf", pdfDocument.Id.ToString(), $"Uploaded file: {pdfDocument.FileName}");

            return MapToDto(pdfDocument);
        }

        public async Task<IEnumerable<PdfDocumentDto>> GetWorkspacePdfsAsync(Guid workspaceId)
        {
            var pdfs = await _pdfRepository.GetAllByWorkspaceIdAsync(workspaceId);
            return pdfs.Select(MapToDto);
        }

        public async Task<PagedResult<PdfDocumentDto>> GetPagedWorkspacePdfsAsync(Guid workspaceId, int page, int pageSize)
        {
            var (items, totalCount) = await _pdfRepository.GetPagedByWorkspaceIdAsync(workspaceId, page, pageSize);
            
            return new PagedResult<PdfDocumentDto>
            {
                Items = items.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        public async Task<PdfDocumentDto?> GetPdfByIdAsync(Guid id)
        {
            var pdf = await _pdfRepository.GetByIdAsync(id);
            return pdf == null ? null : MapToDto(pdf);
        }

        public async Task<byte[]> DownloadPdfAsync(Guid id)
        {
            var pdf = await _pdfRepository.GetByIdAsync(id);
            if (pdf == null)
            {
                throw new Exception("PDF not found");
            }

            return await _fileStorageService.GetFileAsync(pdf.FilePath);
        }

        public async Task DeletePdfAsync(Guid id)
        {
            var pdf = await _pdfRepository.GetByIdAsync(id);
            if (pdf == null)
            {
                throw new Exception("PDF not found");
            }

            // Delete file from storage
            await _fileStorageService.DeleteFileAsync(pdf.FilePath);

            // Delete from database
            await _pdfRepository.DeleteAsync(pdf);

            await _auditService.LogActionAsync(pdf.UploadedById, "DELETE_PDF", "Pdf", id.ToString(), $"Deleted file: {pdf.FileName}");
        }

        private static PdfDocumentDto MapToDto(PdfDocument pdf)
        {
            return new PdfDocumentDto(
                pdf.Id,
                pdf.FileName,
                pdf.FileSize,
                pdf.UploadedAt,
                pdf.WorkspaceId,
                pdf.UploadedById
            );
        }
    }
}
