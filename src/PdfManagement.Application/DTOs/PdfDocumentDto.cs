using System;

namespace PdfManagement.Application.DTOs
{
    public record PdfDocumentDto(
        Guid Id,
        string FileName,
        long FileSize,
        DateTime UploadedAt,
        Guid WorkspaceId,
        Guid UploadedById
    );

    public record UploadPdfDto(
        string FileName,
        byte[] FileData,
        Guid WorkspaceId
    );
}
