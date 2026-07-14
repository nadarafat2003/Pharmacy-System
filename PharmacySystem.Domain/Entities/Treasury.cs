namespace PharmacySystem.Domain.Entities;

public class Treasury : BaseEntity
{
    public string Name { get; set; } = default!;

    public string Code { get; set; } = default!;

    public decimal Balance { get; set; }

    public bool IsActive { get; set; } = true;
}
