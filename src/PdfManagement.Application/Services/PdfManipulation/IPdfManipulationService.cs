using System.Threading.Tasks;
using PdfManagement.Application.DTOs;

namespace PdfManagement.Application.Services.PdfManipulation
{
    public interface IPdfManipulationService
    {
        Task<PdfManipulationResult> MergePdfsAsync(MergePdfsDto dto);
        Task<PdfManipulationResult[]> SplitPdfAsync(SplitPdfDto dto);
        Task<PdfManipulationResult> SelectPagesAsync(SelectPagesDto dto);
        Task<PdfManipulationResult> RotatePdfAsync(RotatePdfDto dto);
        Task<PdfManipulationResult> AddPasswordAsync(AddPasswordDto dto);
        Task<PdfManipulationResult> RemovePasswordAsync(RemovePasswordDto dto);
        Task<PdfManipulationResult> PageNUpAsync(PageNUpDto dto);
        Task<PdfManipulationResult> DeletePagesAsync(DeletePagesDto dto);
    }
}
