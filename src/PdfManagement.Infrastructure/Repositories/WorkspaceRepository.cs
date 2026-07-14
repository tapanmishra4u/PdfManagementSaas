using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PdfManagement.Domain.Entities;
using PdfManagement.Domain.Interfaces;
using PdfManagement.Infrastructure.Persistence;

namespace PdfManagement.Infrastructure.Repositories
{
    public class WorkspaceRepository : IWorkspaceRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkspaceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Workspace?> GetByIdAsync(Guid id)
        {
            return await _context.Workspaces
                .Include(w => w.PdfDocuments)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<IEnumerable<Workspace>> GetAllByUserIdAsync(Guid userId)
        {
            return await _context.Workspaces
                .Where(w => w.OwnerId == userId || w.Members.Any(m => m.UserId == userId))
                .ToListAsync();
        }

        public async Task AddAsync(Workspace workspace)
        {
            await _context.Workspaces.AddAsync(workspace);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Workspace workspace)
        {
            _context.Workspaces.Update(workspace);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Workspace workspace)
        {
            _context.Workspaces.Remove(workspace);
            await _context.SaveChangesAsync();
        }

        public async Task AddMemberAsync(WorkspaceMember member)
        {
            await _context.Set<WorkspaceMember>().AddAsync(member);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveMemberAsync(WorkspaceMember member)
        {
            _context.Set<WorkspaceMember>().Remove(member);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<WorkspaceMember>> GetMembersAsync(Guid workspaceId)
        {
            return await _context.Set<WorkspaceMember>()
                .Include(m => m.User)
                .Where(m => m.WorkspaceId == workspaceId)
                .ToListAsync();
        }
    }
}
