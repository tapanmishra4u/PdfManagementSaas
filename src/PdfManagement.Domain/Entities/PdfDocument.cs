using System;

namespace PdfManagement.Domain.Entities
{
    public class PdfDocument
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty; // Local storage path
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        // Relationships
        public Guid WorkspaceId { get; set; }
        public Workspace? Workspace { get; set; }
        
        public Guid UploadedById { get; set; }
        public User? UploadedBy { get; set; }
    }
}
