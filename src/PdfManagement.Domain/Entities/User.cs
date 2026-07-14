using System;
using System.Collections.Generic;
using PdfManagement.Domain.Enums;

namespace PdfManagement.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Relationships
        public ICollection<Workspace> Workspaces { get; set; } = new List<Workspace>();
        public ICollection<WorkspaceMember> JoinedWorkspaces { get; set; } = new List<WorkspaceMember>();
    }
}
