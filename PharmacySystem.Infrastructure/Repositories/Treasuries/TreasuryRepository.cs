using Microsoft.EntityFrameworkCore;
using PharmacySystem.Application.Interfaces.Repositories;
using PharmacySystem.Common.Extensions.Pagination;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Infrastructure.Persistence.Context;

namespace PharmacySystem.Infrastructure.Repositories.Treasuries;

public sealed class TreasuryRepository : ITreasuryRepository
{
    private readonly ApplicationDbContext _context;

    public TreasuryRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<Treasury>> GetAllAsync(
        PageParameters pageParameters,
        string? search,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Treasury> query =
            _context.Treasuries
                .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchTerm = search.Trim();

            query = query.Where(x =>
                x.Name.Contains(searchTerm) ||
                x.Code.Contains(searchTerm));
        }

        return await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Code)
            .ToPagedListAsync(
                pageParameters,
                cancellationToken);
    }

    public Task<Treasury?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.Treasuries
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public Task<bool> CodeExistsAsync(
        string code,
        Guid? excludedId = null,
        CancellationToken cancellationToken = default)
    {
        return _context.Treasuries
            .AsNoTracking()
            .AnyAsync(
                x => x.Code == code &&
                     (!excludedId.HasValue ||
                      x.Id != excludedId.Value),
                cancellationToken);
    }

    public async Task CreateAsync(
        Treasury treasury,
        CancellationToken cancellationToken = default)
    {
        await _context.Treasuries.AddAsync(
            treasury,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task UpdateAsync(
        Treasury treasury,
        CancellationToken cancellationToken = default)
    {
        _context.Treasuries.Update(treasury);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task SoftDeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Treasury? treasury =
            await _context.Treasuries
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

        if (treasury is null)
        {
            return;
        }
        treasury.IsDeleted = true;
        treasury.DeletedAt = DateTime.UtcNow;
        treasury.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(
            cancellationToken);
    }
  
}
