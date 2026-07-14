using System;

namespace PharmacySystem.Application.DTOs.Treasuries;

/// <summary>
/// Data Transfer Object that represents a treasury record.
/// </summary>
public class TreasuryDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the treasury.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of the treasury.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Gets or sets the code of the treasury.
    /// </summary>
    public string Code { get; set; } = default!;

    /// <summary>
    /// Gets or sets the current balance of the treasury.
    /// </summary>
    public decimal Balance { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the treasury is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Gets or sets the creation timestamp of the treasury record.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the last update timestamp of the treasury record, if any.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
