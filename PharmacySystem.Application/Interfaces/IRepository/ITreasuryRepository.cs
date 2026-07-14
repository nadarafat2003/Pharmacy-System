using PharmacySystem.Common.Extensions.Pagination;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Application.Interfaces.Repositories;

public interface ITreasuryRepository
{
    Task<PagedList<Treasury>> GetAllAsync(
        PageParameters pageParameters,
        string? search,
        CancellationToken cancellationToken = default);

    Task<Treasury?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> CodeExistsAsync(
        string code,
        Guid? excludedId = null,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        Treasury treasury,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Treasury treasury,
        CancellationToken cancellationToken = default);

    Task SoftDeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
 
    
    }
