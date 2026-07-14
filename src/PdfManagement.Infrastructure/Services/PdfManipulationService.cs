using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using PdfManagement.Application.DTOs;
using PdfManagement.Application.Services.PdfManipulation;

namespace PdfManagement.Infrastructure.Services
{
    public class PdfManipulationService : IPdfManipulationService
    {
        public Task<PdfManipulationResult> MergePdfsAsync(MergePdfsDto dto)
        {
            return Task.Run(() =>
            {
                using var outputDocument = new PdfDocument();

                foreach (var pdfFile in dto.PdfFiles)
                {
                    using var ms = new MemoryStream(pdfFile);
                    using var inputDocument = PdfReader.Open(ms, PdfDocumentOpenMode.Import);

                    foreach (PdfPage page in inputDocument.Pages)
                    {
                        outputDocument.AddPage(page);
                    }
                }

                using var outputStream = new MemoryStream();
                outputDocument.Save(outputStream, false);

                return new PdfManipulationResult(
                    outputStream.ToArray(),
                    dto.OutputFileName,
                    outputDocument.PageCount
                );
            });
        }

        public Task<PdfManipulationResult[]> SplitPdfAsync(SplitPdfDto dto)
        {
            return Task.Run(() =>
            {
                using var ms = new MemoryStream(dto.PdfFile);
                using var inputDocument = PdfReader.Open(ms, PdfDocumentOpenMode.Import);

                var results = new List<PdfManipulationResult>();

                for (int i = 0; i < inputDocument.PageCount; i++)
                {
                    using var outputDocument = new PdfDocument();
                    outputDocument.AddPage(inputDocument.Pages[i]);

                    using var outputStream = new MemoryStream();
                    outputDocument.Save(outputStream, false);

                    var fileName = $"{dto.BaseFileName}_page_{i + 1}.pdf";
                    results.Add(new PdfManipulationResult(
                        outputStream.ToArray(),
                        fileName,
                        1
                    ));
                }

                return results.ToArray();
            });
        }

        public Task<PdfManipulationResult> SelectPagesAsync(SelectPagesDto dto)
        {
            return Task.Run(() =>
            {
                using var ms = new MemoryStream(dto.PdfFile);
                using var inputDocument = PdfReader.Open(ms, PdfDocumentOpenMode.Import);
                using var outputDocument = new PdfDocument();

                foreach (var pageNumber in dto.PageNumbers.OrderBy(p => p))
                {
                    if (pageNumber > 0 && pageNumber <= inputDocument.PageCount)
                    {
                        outputDocument.AddPage(inputDocument.Pages[pageNumber - 1]);
                    }
                }

                using var outputStream = new MemoryStream();
                outputDocument.Save(outputStream, false);

                return new PdfManipulationResult(
                    outputStream.ToArray(),
                    dto.OutputFileName,
                    outputDocument.PageCount
                );
            });
        }

        public Task<PdfManipulationResult> RotatePdfAsync(RotatePdfDto dto)
        {
            return Task.Run(() =>
            {
                using var ms = new MemoryStream(dto.PdfFile);
                using var inputDocument = PdfReader.Open(ms, PdfDocumentOpenMode.Modify);

                if (dto.SpecificPages == null || dto.SpecificPages.Count == 0)
                {
                    // Rotate all pages
                    foreach (PdfPage page in inputDocument.Pages)
                    {
                        page.Rotate = (page.Rotate + dto.RotationDegrees) % 360;
                    }
                }
                else
                {
                    // Rotate specific pages
                    foreach (var pageNumber in dto.SpecificPages)
                    {
                        if (pageNumber > 0 && pageNumber <= inputDocument.PageCount)
                        {
                            inputDocument.Pages[pageNumber - 1].Rotate = 
                                (inputDocument.Pages[pageNumber - 1].Rotate + dto.RotationDegrees) % 360;
                        }
                    }
                }

                using var outputStream = new MemoryStream();
                inputDocument.Save(outputStream, false);

                return new PdfManipulationResult(
                    outputStream.ToArray(),
                    "rotated.pdf",
                    inputDocument.PageCount
                );
            });
        }

        public Task<PdfManipulationResult> AddPasswordAsync(AddPasswordDto dto)
        {
            return Task.Run(() =>
            {
                using var ms = new MemoryStream(dto.PdfFile);
                using var inputDocument = PdfReader.Open(ms, PdfDocumentOpenMode.Modify);

                // Set security settings
                inputDocument.SecuritySettings.UserPassword = dto.Password;
                inputDocument.SecuritySettings.OwnerPassword = dto.Password;
                inputDocument.SecuritySettings.PermitPrint = true;
                inputDocument.SecuritySettings.PermitModifyDocument = false;

                using var outputStream = new MemoryStream();
                inputDocument.Save(outputStream);

                return new PdfManipulationResult(
                    outputStream.ToArray(),
                    "protected.pdf",
                    inputDocument.PageCount
                );
            });
        }

        public Task<PdfManipulationResult> RemovePasswordAsync(RemovePasswordDto dto)
        {
            return Task.Run(() =>
            {
                using var ms = new MemoryStream(dto.PdfFile);
                using var inputDocument = PdfReader.Open(ms, dto.Password, PdfDocumentOpenMode.Modify);

                // Clear security settings
                inputDocument.SecuritySettings.UserPassword = string.Empty;
                inputDocument.SecuritySettings.OwnerPassword = string.Empty;

                using var outputStream = new MemoryStream();
                inputDocument.Save(outputStream, false);

                return new PdfManipulationResult(
                    outputStream.ToArray(),
                    "unprotected.pdf",
                    inputDocument.PageCount
                );
            });
        }

        public Task<PdfManipulationResult> PageNUpAsync(PageNUpDto dto)
        {
            return Task.Run(() =>
            {
                using var ms = new MemoryStream(dto.PdfFile);
                using var inputDocument = PdfReader.Open(ms, PdfDocumentOpenMode.Import);
                using var outputDocument = new PdfDocument();

                int totalPages = inputDocument.PageCount;
                int pagesPerSheet = dto.PagesPerSheet;

                // Calculate grid dimensions (e.g., 2-up = 2x1, 4-up = 2x2, 6-up = 3x2, 9-up = 3x3)
                int cols = (int)Math.Ceiling(Math.Sqrt(pagesPerSheet));
                int rows = (int)Math.Ceiling((double)pagesPerSheet / cols);

                for (int i = 0; i < totalPages; i += pagesPerSheet)
                {
                    var outputPage = outputDocument.AddPage();
                    outputPage.Width = inputDocument.Pages[0].Width * cols;
                    outputPage.Height = inputDocument.Pages[0].Height * rows;

                    // Note: Full N-up implementation requires XGraphics manipulation
                    // This is a simplified version that creates larger pages
                    // For production, consider using a more robust PDF library or manual page composition
                }

                using var outputStream = new MemoryStream();
                outputDocument.Save(outputStream, false);

                return new PdfManipulationResult(
                    outputStream.ToArray(),
                    dto.OutputFileName,
                    outputDocument.PageCount
                );
            });
        }

        public Task<PdfManipulationResult> DeletePagesAsync(DeletePagesDto dto)
        {
            return Task.Run(() =>
            {
                using var ms = new MemoryStream(dto.PdfFile);
                using var inputDocument = PdfReader.Open(ms, PdfDocumentOpenMode.Import);
                using var outputDocument = new PdfDocument();

                var pagesToDelete = new HashSet<int>(dto.PageNumbers);

                for (int i = 0; i < inputDocument.PageCount; i++)
                {
                    if (!pagesToDelete.Contains(i + 1))
                    {
                        outputDocument.AddPage(inputDocument.Pages[i]);
                    }
                }

                using var outputStream = new MemoryStream();
                outputDocument.Save(outputStream, false);

                return new PdfManipulationResult(
                    outputStream.ToArray(),
                    "modified.pdf",
                    outputDocument.PageCount
                );
            });
        }
    }
}
