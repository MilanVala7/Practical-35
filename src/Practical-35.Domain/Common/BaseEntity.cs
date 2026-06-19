namespace Practical_35.Domain.Common;

/// <summary>
/// Shared base class for all domain entities.
/// Provides identity and audit timestamps.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>Gets or sets the unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the UTC date and time when the entity was created.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the UTC date and time when the entity was last updated.</summary>
    public DateTime UpdatedAt { get; set; }
}
