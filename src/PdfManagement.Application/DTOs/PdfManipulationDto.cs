using System.Collections.Generic;

namespace PdfManagement.Application.DTOs
{
    public record MergePdfsDto(
        List<byte[]> PdfFiles,
        string OutputFileName
    );

    public record SplitPdfDto(
        byte[] PdfFile,
        string BaseFileName
    );

    public record SelectPagesDto(
        byte[] PdfFile,
        List<int> PageNumbers,
        string OutputFileName
    );

    public record RotatePdfDto(
        byte[] PdfFile,
        int RotationDegrees,
        List<int>? SpecificPages = null // null = rotate all pages
    );

    public record AddPasswordDto(
        byte[] PdfFile,
        string Password
    );

    public record RemovePasswordDto(
        byte[] PdfFile,
        string Password
    );

    public record PageNUpDto(
        byte[] PdfFile,
        int PagesPerSheet, // 2, 4, 6, 9, etc.
        string OutputFileName
    );

    public record DeletePagesDto(
        byte[] PdfFile,
        List<int> PageNumbers
    );

    public record PdfManipulationResult(
        byte[] ResultFile,
        string FileName,
        int PageCount
    );
}
