namespace PharmacySystem.Application.DTOs.Treasuries;

/// <summary>
/// Contains the values used to update a treasury.
/// </summary>
public class TreasuryUpdateDto
{
    /// <summary>Gets or sets the treasury display name.</summary>
    public string Name { get; set; } = default!;

    /// <summary>Gets or sets the unique treasury code.</summary>
    public string Code { get; set; } = default!;

    /// <summary>Gets or sets the current balance.</summary>
    public decimal Balance { get; set; }

    /// <summary>Gets or sets whether the treasury is active.</summary>
    public bool IsActive { get; set; }
}
