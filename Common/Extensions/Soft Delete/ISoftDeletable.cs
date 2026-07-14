namespace PharmacySystem.Common.Extensions.SoftDelete;

/// <summary>
/// Defines the state required for an entity to support soft deletion.
/// </summary>
public interface ISoftDeletable
{
    /// <summary>Gets or sets whether the entity has been deleted.</summary>
    bool IsDeleted { get; set; }

    /// <summary>Gets or sets the UTC deletion timestamp.</summary>
    DateTime? DeletedAt { get; set; }
}
