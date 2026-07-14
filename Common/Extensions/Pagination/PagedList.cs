using Microsoft.EntityFrameworkCore;

namespace PharmacySystem.Common.Extensions.Pagination;

/// <summary>
/// Represents a materialized page of query results and its metadata.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public class PagedList<T>
{
    /// <summary>Initializes a materialized result page.</summary>
    /// <param name="items">The current page items.</param>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The requested page size.</param>
    /// <param name="totalCount">The total matching item count.</param>
    public PagedList(
        IReadOnlyList<T> items,
        int pageNumber,
        int pageSize,
        int totalCount)
    {
        Items = items;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    /// <summary>Gets the items in the current page.</summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>Gets the one-based current page number.</summary>
    public int PageNumber { get; }

    /// <summary>Gets the requested page size.</summary>
    public int PageSize { get; }

    /// <summary>Gets the total number of matching items.</summary>
    public int TotalCount { get; }

    /// <summary>Gets the total number of available pages.</summary>
    public int TotalPages =>
        TotalCount == 0
            ? 0
            : (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>Gets whether a previous page is available.</summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>Gets whether a subsequent page is available.</summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>Materializes a query into a page.</summary>
    /// <param name="query">The query to count and page.</param>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="cancellationToken">Cancels database operations.</param>
    /// <returns>The materialized page and metadata.</returns>
    public static async Task<PagedList<T>> CreateAsync(
        IQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        int totalCount = await query.CountAsync(cancellationToken);

        List<T> items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<T>(
            items,
            pageNumber,
            pageSize,
            totalCount);
    }
}
