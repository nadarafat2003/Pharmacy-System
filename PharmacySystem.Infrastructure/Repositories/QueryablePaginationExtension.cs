using PharmacySystem.Common.Extensions.Pagination;

namespace PharmacySystem.Infrastructure.Repositories;

/// <summary>
/// Provides pagination helpers for queryable data sources.
/// </summary>
public static class QueryablePaginationExtension
{
    /// <summary>Materializes a query using validated page parameters.</summary>
    /// <typeparam name="T">The queried item type.</typeparam>
    /// <param name="query">The source query.</param>
    /// <param name="parameters">The requested pagination values.</param>
    /// <param name="cancellationToken">Cancels database operations.</param>
    /// <returns>The requested result page.</returns>
    public static Task<PagedList<T>> ToPagedListAsync<T>(
        this IQueryable<T> query,
        PageParameters parameters,
        CancellationToken cancellationToken = default)
    {
        return PagedList<T>.CreateAsync(
            query,
            parameters.PageNumber,
            parameters.PageSize,
            cancellationToken);
    }
}
