using PharmacySystem.Application.DTOs.Common;
using PharmacySystem.Application.DTOs.Treasuries;
using PharmacySystem.Application.Exceptions;
using PharmacySystem.Application.Interfaces.IService;
using PharmacySystem.Application.Interfaces.Repositories;
using PharmacySystem.Application.Mappings;
using PharmacySystem.Common.Extensions.Pagination;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Application.Services;

public sealed class TreasuryService : ITreasuryService
{
    private readonly ITreasuryRepository _repository;

    public TreasuryService(
        ITreasuryRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<TreasuryDto>> GetAllAsync(
     PageParameters pageParameters,
     string? search,
     CancellationToken cancellationToken = default)
    {
        PagedList<Treasury> result =
            await _repository.GetAllAsync(
                pageParameters,
                search,
                cancellationToken);

        return new PagedResult<TreasuryDto>(
            TreasuryMappings.ToDtoList(result.Items),
            result.PageNumber,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<TreasuryDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Treasury? treasury =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        return treasury == null?null:TreasuryMappings.ToDto(treasury);
    }

    public async Task<TreasuryDto> CreateAsync(
       TreasuryCreateDto request,
       CancellationToken cancellationToken = default)
    {
        Treasury treasury =
            TreasuryMappings.ToEntity(request);

        bool isCodeUnique =
            await EnsureCodeIsUniqueAsync(
                treasury.Code,
                cancellationToken: cancellationToken);

        if (!isCodeUnique)
        {
            throw new ConflictException(
                $"Treasury code '{treasury.Code}' already exists.");
        }

        await _repository.CreateAsync(
            treasury,
            cancellationToken);

        return TreasuryMappings.ToDto(treasury);
    }

    public async Task<TreasuryDto> UpdateAsync(
    Guid id,
    TreasuryUpdateDto request,
    CancellationToken cancellationToken = default)
    {
        Treasury? exsit_treasury =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (exsit_treasury == null)
        {
            throw new NotFoundException($"Treasury with ID '{id}' not found.");
        }

        bool isCodeUnique =
            await EnsureCodeIsUniqueAsync(
                exsit_treasury.Code,
                excludedId: id,
                cancellationToken: cancellationToken);

        if (!isCodeUnique)
        {
            throw new ConflictException(
                $"Treasury code '{exsit_treasury.Code}' already exists.");
        }
        TreasuryMappings.ToEntity(exsit_treasury, request);

        exsit_treasury.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(
            exsit_treasury,
            cancellationToken);

        return TreasuryMappings.ToDto(exsit_treasury);
    }
    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {

        Treasury? exsit_treasury =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (exsit_treasury == null)
        {
            throw new NotFoundException($"Treasury with ID '{id}' not found.");
        }

        await _repository.SoftDeleteAsync(
            id,
            cancellationToken);
    }

    private async Task<bool> EnsureCodeIsUniqueAsync(
      string code,
      Guid? excludedId = null,
      CancellationToken cancellationToken = default)
    {
        bool codeExists =
            await _repository.CodeExistsAsync(
                code,
                excludedId,
                cancellationToken);

        return !codeExists;
    }
}

