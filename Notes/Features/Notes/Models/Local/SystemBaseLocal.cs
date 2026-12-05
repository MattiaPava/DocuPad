namespace Features.Notes.Models.Local;

/// <summary>
/// Base class for local entities with hybrid persistence and sync management.
/// Tracks sync state between local SQLite and remote cloud storage.
/// </summary>
public abstract class SystemBaseLocal
{
    /// <summary>
    /// Unique identifier for the entity (matches remote entity if synced)
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Tenant/User identifier
    /// </summary>
    public Guid IdEnte { get; set; }

    /// <summary>
    /// User who created this entity
    /// </summary>
    public Guid CreatedById { get; set; }

    /// <summary>
    /// DateTime when entity was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who last modified this entity
    /// </summary>
    public Guid? ModifiedById { get; set; }

    /// <summary>
    /// DateTime when entity was last modified
    /// </summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>
    /// User who deleted this entity (soft delete)
    /// </summary>
    public Guid? DeletedById { get; set; }

    /// <summary>
    /// DateTime when entity was deleted (soft delete)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Indicates if entity is soft deleted
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Version number for optimistic concurrency control
    /// </summary>
    public int Version { get; set; } = 1;

    // ========== LOCAL-FIRST HYBRID PERSISTENCE METADATA ==========

    /// <summary>
    /// Current state of this entity regarding remote synchronization.
    /// Values: Created (new, not synced), Modified (changed locally), Synced (up to date with remote), 
    ///         Deleted (marked for deletion), Conflict (differs from remote)
    /// </summary>
    public string SyncState { get; set; } = "Created"; // Default: not yet synced

    /// <summary>
    /// DateTime of last successful synchronization with remote storage.
    /// Null if never synced.
    /// </summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <summary>
    /// DateTime of last failed synchronization attempt (for retry logic).
    /// Helps identify entities that need manual intervention.
    /// </summary>
    public DateTime? LastSyncFailedAt { get; set; }

    /// <summary>
    /// Error message from last failed sync attempt.
    /// Provides context for debugging sync failures.
    /// </summary>
    public string? LastSyncError { get; set; }

    /// <summary>
    /// Number of attempted synchronizations for this entity.
    /// Used for exponential backoff strategies.
    /// </summary>
    public int SyncAttempts { get; set; } = 0;

    /// <summary>
    /// Remote entity version when last successfully synced.
    /// Used for conflict detection and merge strategies.
    /// </summary>
    public int? RemoteVersion { get; set; }

    /// <summary>
    /// DateTime of the remote entity when last synced.
    /// Used to detect changes on remote without full sync.
    /// </summary>
    public DateTime? RemoteModifiedAt { get; set; }

    /// <summary>
    /// Change tracking hash (e.g., SHA256 of entity state).
    /// Useful for quick dirty-state detection.
    /// </summary>
    public string? LocalChangeHash { get; set; }

    /// <summary>
    /// Change tracking hash of remote entity.
    /// Compared against LocalChangeHash for conflict detection.
    /// </summary>
    public string? RemoteChangeHash { get; set; }

    /// <summary>
    /// Flag indicating if this entity has pending changes that haven't been synced.
    /// True = local changes, False = synced or not modified since last sync.
    /// </summary>
    public bool IsDirty { get; set; } = true; // Default: dirty (needs sync)

    /// <summary>
    /// Flag indicating if this entity is currently being synced.
    /// Prevents concurrent sync operations.
    /// </summary>
    public bool IsSyncing { get; set; } = false;

    /// <summary>
    /// Custom metadata for sync strategy selection.
    /// Example: {"priority": "high", "syncStrategy": "cloud-first"}
    /// </summary>
    public string? SyncMetadata { get; set; }

    // ========== HELPER METHODS ==========

    /// <summary>
    /// Marks entity as modified and sets dirty flag.
    /// </summary>
    public virtual void MarkModified(Guid modifiedById)
    {
        ModifiedById = modifiedById;
        ModifiedAt = DateTime.UtcNow;
        Version++;
        IsDirty = true;
        SyncState = "Modified";
    }

    /// <summary>
    /// Marks entity as soft-deleted and sets dirty flag.
    /// </summary>
    public virtual void MarkDeleted(Guid deletedById)
    {
        DeletedById = deletedById;
        DeletedAt = DateTime.UtcNow;
        IsDeleted = true;
        IsDirty = true;
        SyncState = "Deleted";
    }

    /// <summary>
    /// Marks entity as successfully synced with remote.
    /// </summary>
    public virtual void MarkSynced(int remoteVersion, DateTime remoteModifiedAt)
    {
        LastSyncedAt = DateTime.UtcNow;
        RemoteVersion = remoteVersion;
        RemoteModifiedAt = remoteModifiedAt;
        IsDirty = false;
        SyncState = "Synced";
        SyncAttempts = 0;
        LastSyncError = null;
        LastSyncFailedAt = null;
    }

    /// <summary>
    /// Marks sync attempt as failed with error message.
    /// </summary>
    public virtual void MarkSyncFailed(string errorMessage)
    {
        LastSyncFailedAt = DateTime.UtcNow;
        LastSyncError = errorMessage;
        SyncAttempts++;
        SyncState = "Failed";
        IsSyncing = false;
    }

    /// <summary>
    /// Marks entity as having a conflict between local and remote versions.
    /// </summary>
    public virtual void MarkConflict(int remoteVersion, DateTime remoteModifiedAt)
    {
        RemoteVersion = remoteVersion;
        RemoteModifiedAt = remoteModifiedAt;
        SyncState = "Conflict";
        IsSyncing = false;
    }

    /// <summary>
    /// Resets dirty flag and clears local change tracking.
    /// </summary>
    public virtual void ResetDirtyFlag()
    {
        IsDirty = false;
        LocalChangeHash = null;
    }
}
