namespace Shared.Core.Models;

/// <summary>
/// System entity with audit trail (creation and modification tracking)
/// </summary>
public abstract class SystemEntity : BaseEntity
{
    /// <summary>
    /// User ID who created this entity
    /// </summary>
    public Guid CreatedById { get; set; }

    /// <summary>
    /// DateTime when entity was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User ID who last modified this entity
    /// </summary>
    public Guid? ModifiedById { get; set; }

    /// <summary>
    /// DateTime when entity was last modified
    /// </summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>
    /// Indicates if entity is soft deleted
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// DateTime when entity was deleted (soft delete)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// User ID who deleted this entity
    /// </summary>
    public Guid? DeletedById { get; set; }

    /// <summary>
    /// Version number for optimistic concurrency
    /// </summary>
    public int Version { get; set; } = 1;

    /// <summary>
    /// Mark entity for deletion (soft delete)
    /// </summary>
    public void MarkAsDeleted(Guid userId)
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        DeletedById = userId;
        Version++;
    }

    /// <summary>
    /// Update modification tracking
    /// </summary>
    public void UpdateModification(Guid userId)
    {
        ModifiedById = userId;
        ModifiedAt = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Restore a soft-deleted entity
    /// </summary>
    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        DeletedById = null;
        Version++;
    }

    protected SystemEntity() : base()
    {
    }

    protected SystemEntity(Guid idEnte, Guid createdById) : base(idEnte)
    {
        CreatedById = createdById;
    }
}
