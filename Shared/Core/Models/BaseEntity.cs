namespace Shared.Core.Models;

/// <summary>
/// Base entity class with Id and tenant identification
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unique identifier for the entity
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Entity tenant/user identifier
    /// </summary>
    public Guid IdEnte { get; set; }

    protected BaseEntity()
    {
    }

    protected BaseEntity(Guid idEnte)
    {
        IdEnte = idEnte;
    }
}
