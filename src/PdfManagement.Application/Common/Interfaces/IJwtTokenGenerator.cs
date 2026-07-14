using PdfManagement.Domain.Entities;

namespace PdfManagement.Application.Common.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
