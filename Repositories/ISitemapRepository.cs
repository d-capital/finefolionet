using Finefolio.ValuationApi.Models;

namespace Finefolio.ValuationApi.Repositories;

public interface ISitemapRepository
{
    Task<IReadOnlyList<SitemapEntryDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<SitemapEntryDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<SitemapEntryDto?> CreateAsync(SitemapEntryWriteRequest request, CancellationToken cancellationToken);
    Task<SitemapEntryDto?> UpdateByIdAsync(
        int id,
        SitemapEntryWriteRequest request,
        CancellationToken cancellationToken);
    Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken);
}
