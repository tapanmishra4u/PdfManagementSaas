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
    public class PdfRepository : IPdfRepository
    {
        private readonly ApplicationDbContext _context;

        public PdfRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PdfDocument?> GetByIdAsync(Guid id)
        {
            return await _context.PdfDocuments
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<PdfDocument>> GetAllByWorkspaceIdAsync(Guid workspaceId)
        {
            return await _context.PdfDocuments
                .Where(p => p.WorkspaceId == workspaceId)
                .ToListAsync();
        }

        public async Task<(IEnumerable<PdfDocument> Items, int TotalCount)> GetPagedByWorkspaceIdAsync(Guid workspaceId, int page, int pageSize)
        {
            var query = _context.PdfDocuments
                .Where(p => p.WorkspaceId == workspaceId);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.UploadedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task AddAsync(PdfDocument pdfDocument)
        {
            await _context.PdfDocuments.AddAsync(pdfDocument);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(PdfDocument pdfDocument)
        {
            _context.PdfDocuments.Remove(pdfDocument);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PdfDocument pdfDocument)
        {
            _context.PdfDocuments.Update(pdfDocument);
            await _context.SaveChangesAsync();
        }
    }
}
