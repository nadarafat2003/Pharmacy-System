namespace PharmacySystem.Application.DTOs.Treasuries;

/// <summary>
/// Contains the values required to create a treasury.
/// </summary>
public class TreasuryCreateDto
{
    /// <summary>Gets or sets the treasury display name.</summary>
    public string Name { get; set; } = default!;

    /// <summary>Gets or sets the unique treasury code.</summary>
    public string Code { get; set; } = default!;

    /// <summary>Gets or sets the opening balance.</summary>
    public decimal Balance { get; set; }
}
