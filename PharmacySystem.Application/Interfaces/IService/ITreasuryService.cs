using PharmacySystem.Application.DTOs.Common;
using PharmacySystem.Application.DTOs.Treasuries;
using PharmacySystem.Common.Extensions.Pagination;

namespace PharmacySystem.Application.Interfaces.IService;

public interface ITreasuryService
{
    Task<PagedResult<TreasuryDto>> GetAllAsync(
        PageParameters pageParameters,
        string? search,
        CancellationToken cancellationToken = default);

    Task<TreasuryDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<TreasuryDto> CreateAsync(
        TreasuryCreateDto request,
        CancellationToken cancellationToken = default);

    Task<TreasuryDto> UpdateAsync(
        Guid id,
        TreasuryUpdateDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}