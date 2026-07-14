using System;
using System.Collections.Generic;

namespace PdfManagement.Domain.Entities
{
    public class Workspace
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Relationships
        public Guid OwnerId { get; set; }
        public User? Owner { get; set; }
        
        public ICollection<PdfDocument> PdfDocuments { get; set; } = new List<PdfDocument>();
        public ICollection<WorkspaceMember> Members { get; set; } = new List<WorkspaceMember>();
    }
}
