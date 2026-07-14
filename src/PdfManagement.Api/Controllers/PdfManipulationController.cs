using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PdfManagement.Application.DTOs;
using PdfManagement.Application.Services.PdfManipulation;

namespace PdfManagement.Api.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class PdfManipulationController : ControllerBase
    {
        private readonly IPdfManipulationService _pdfManipulationService;

        public PdfManipulationController(IPdfManipulationService pdfManipulationService)
        {
            _pdfManipulationService = pdfManipulationService;
        }

        [HttpPost("merge")]
        public async Task<IActionResult> MergePdfs([FromForm] IFormFileCollection files, [FromForm] string outputFileName)
        {
            var pdfFiles = new System.Collections.Generic.List<byte[]>();

            foreach (var file in files)
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                pdfFiles.Add(ms.ToArray());
            }

            var dto = new MergePdfsDto(pdfFiles, outputFileName);
            var result = await _pdfManipulationService.MergePdfsAsync(dto);

            return File(result.ResultFile, "application/pdf", result.FileName);
        }

        [HttpPost("split")]
        public async Task<IActionResult> SplitPdf([FromForm] IFormFile file, [FromForm] string baseFileName)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var dto = new SplitPdfDto(ms.ToArray(), baseFileName);
            var results = await _pdfManipulationService.SplitPdfAsync(dto);

            // Return first page as example (in production, might want to zip all pages)
            return File(results[0].ResultFile, "application/pdf", results[0].FileName);
        }

        [HttpPost("select-pages")]
        public async Task<IActionResult> SelectPages([FromForm] IFormFile file, [FromForm] string pageNumbers, [FromForm] string outputFileName)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var pages = pageNumbers.Split(',').Select(int.Parse).ToList();
            var dto = new SelectPagesDto(ms.ToArray(), pages, outputFileName);
            var result = await _pdfManipulationService.SelectPagesAsync(dto);

            return File(result.ResultFile, "application/pdf", result.FileName);
        }

        [HttpPost("rotate")]
        public async Task<IActionResult> RotatePdf([FromForm] IFormFile file, [FromForm] int rotationDegrees, [FromForm] string? specificPages = null)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var pages = string.IsNullOrEmpty(specificPages) 
                ? null 
                : specificPages.Split(',').Select(int.Parse).ToList();

            var dto = new RotatePdfDto(ms.ToArray(), rotationDegrees, pages);
            var result = await _pdfManipulationService.RotatePdfAsync(dto);

            return File(result.ResultFile, "application/pdf", result.FileName);
        }

        [HttpPost("add-password")]
        public async Task<IActionResult> AddPassword([FromForm] IFormFile file, [FromForm] string password)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var dto = new AddPasswordDto(ms.ToArray(), password);
            var result = await _pdfManipulationService.AddPasswordAsync(dto);

            return File(result.ResultFile, "application/pdf", result.FileName);
        }

        [HttpPost("remove-password")]
        public async Task<IActionResult> RemovePassword([FromForm] IFormFile file, [FromForm] string password)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var dto = new RemovePasswordDto(ms.ToArray(), password);
            var result = await _pdfManipulationService.RemovePasswordAsync(dto);

            return File(result.ResultFile, "application/pdf", result.FileName);
        }

        [HttpPost("page-nup")]
        public async Task<IActionResult> PageNUp([FromForm] IFormFile file, [FromForm] int pagesPerSheet, [FromForm] string outputFileName)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var dto = new PageNUpDto(ms.ToArray(), pagesPerSheet, outputFileName);
            var result = await _pdfManipulationService.PageNUpAsync(dto);

            return File(result.ResultFile, "application/pdf", result.FileName);
        }

        [HttpPost("delete-pages")]
        public async Task<IActionResult> DeletePages([FromForm] IFormFile file, [FromForm] string pageNumbers)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var pages = pageNumbers.Split(',').Select(int.Parse).ToList();
            var dto = new DeletePagesDto(ms.ToArray(), pages);
            var result = await _pdfManipulationService.DeletePagesAsync(dto);

            return File(result.ResultFile, "application/pdf", result.FileName);
        }
    }
}
