using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace PharmacySystem.Common.Extensions.Pagination;

/// <summary>
/// Defines validated pagination values accepted by list endpoints.
/// </summary>
[DebuggerDisplay("PageNumber = {PageNumber}, PageSize = {PageSize}")]
public sealed class PageParameters
{
    /// <summary>The largest page size accepted by the API.</summary>
    public const int MaxPageSize = 100;

    private int _pageSize = 20;

    /// <summary>Gets the one-based page number. The default is 1.</summary>
    [Range(1, int.MaxValue)]
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Gets the requested page size, capped at <see cref="MaxPageSize"/>.
    /// The default is 20.
    /// </summary>
    [Range(1, MaxPageSize)]
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = Math.Min(value, MaxPageSize);
    }
}
