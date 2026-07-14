using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PdfManagement.Application.Common.Models;
using PdfManagement.Application.DTOs;
using PdfManagement.Application.Services.Pdfs;

namespace PdfManagement.Api.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class PdfController : ControllerBase
    {
        private readonly IPdfService _pdfService;

        public PdfController(IPdfService pdfService)
        {
            _pdfService = pdfService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadPdf([FromForm] IFormFile file, [FromForm] Guid workspaceId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("No file uploaded"));
            }

            if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Only PDF files are allowed"));
            }

            var userId = GetCurrentUserId();

            using var memoryStream = new System.IO.MemoryStream();
            await file.CopyToAsync(memoryStream);

            var uploadDto = new UploadPdfDto(
                file.FileName,
                memoryStream.ToArray(),
                workspaceId
            );

            var result = await _pdfService.UploadPdfAsync(userId, uploadDto);
            return Ok(ApiResponse<PdfDocumentDto>.SuccessResponse(result, "File uploaded successfully"));
        }

        [HttpGet("workspace/{workspaceId}")]
        public async Task<IActionResult> GetWorkspacePdfs(Guid workspaceId, [FromQuery] QueryParameters query)
        {
            var pdfs = await _pdfService.GetPagedWorkspacePdfsAsync(workspaceId, query.Page, query.PageSize);
            return Ok(ApiResponse<PagedResult<PdfDocumentDto>>.SuccessResponse(pdfs));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPdfById(Guid id)
        {
            var pdf = await _pdfService.GetPdfByIdAsync(id);
            if (pdf == null)
            {
                return NotFound();
            }
            return Ok(ApiResponse<PdfDocumentDto>.SuccessResponse(pdf));
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadPdf(Guid id)
        {
            var pdfData = await _pdfService.DownloadPdfAsync(id);
            var pdf = await _pdfService.GetPdfByIdAsync(id);

            return File(pdfData, "application/pdf", pdf?.FileName ?? "document.pdf");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePdf(Guid id)
        {
            await _pdfService.DeletePdfAsync(id);
            return Ok(ApiResponse<object>.SuccessResponse(null, "File deleted successfully"));
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new UnauthorizedAccessException("User ID not found in token");
            }
            return Guid.Parse(userIdClaim);
        }
    }
}
