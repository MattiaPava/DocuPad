namespace Features.Notes.Persistence.Sync;

using Microsoft.Extensions.Logging;
using Features.Notes.Models.Local;

/// <summary>
/// Enum for sync state management.
/// Tracks the synchronization status of an entity between local and remote storage.
/// </summary>
public enum SyncStateEnum
{
    /// <summary>
    /// Entity created locally, not yet synced to remote
    /// </summary>
    Created = 0,

    /// <summary>
    /// Entity modified locally, changes not yet synced
    /// </summary>
    Modified = 1,

    /// <summary>
    /// Entity successfully synced with remote, local and remote in sync
    /// </summary>
    Synced = 2,

    /// <summary>
    /// Entity marked for deletion locally, deletion not yet synced
    /// </summary>
    Deleted = 3,

    /// <summary>
    /// Sync operation failed, entity needs retry
    /// </summary>
    Failed = 4,

    /// <summary>
    /// Entity has conflicting changes between local and remote
    /// </summary>
    Conflict = 5,

    /// <summary>
    /// Sync currently in progress for this entity
    /// </summary>
    Syncing = 6
}

/// <summary>
/// Result of a sync operation containing success/failure info and updated entity.
/// </summary>
public class SyncResult<T> where T : SystemBaseLocal
{
    /// <summary>
    /// Whether the sync operation succeeded
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// The entity after sync (may be updated with remote data)
    /// </summary>
    public T? Entity { get; set; }

    /// <summary>
    /// Error message if sync failed
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Timestamp of sync operation
    /// </summary>
    public DateTime SyncedAt { get; set; }

    /// <summary>
    /// Whether conflict was detected and needs resolution
    /// </summary>
    public bool HasConflict { get; set; }

    /// <summary>
    /// Remote version if conflict detected
    /// </summary>
    public int? RemoteVersion { get; set; }

    public SyncResult()
    {
        SyncedAt = DateTime.UtcNow;
    }

    public static SyncResult<T> Success(T entity, int? remoteVersion = null)
    {
        return new SyncResult<T>
        {
            IsSuccess = true,
            Entity = entity,
            RemoteVersion = remoteVersion,
            SyncedAt = DateTime.UtcNow
        };
    }

    public static SyncResult<T> Failure(string errorMessage, T? entity = null)
    {
        return new SyncResult<T>
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            Entity = entity,
            SyncedAt = DateTime.UtcNow
        };
    }

    public static SyncResult<T> Conflict(T entity, int remoteVersion, DateTime remoteModifiedAt)
    {
        return new SyncResult<T>
        {
            IsSuccess = false,
            HasConflict = true,
            Entity = entity,
            RemoteVersion = remoteVersion,
            ErrorMessage = $"Conflict detected: local modified at {entity.ModifiedAt}, remote modified at {remoteModifiedAt}",
            SyncedAt = DateTime.UtcNow
        };
    }
}

/// <summary>
/// Configuration for sync strategy and retry behavior.
/// </summary>
public class SyncConfiguration
{
    /// <summary>
    /// Maximum number of sync retry attempts
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 5;

    /// <summary>
    /// Initial delay in milliseconds before first retry
    /// </summary>
    public int InitialRetryDelayMs { get; set; } = 500;

    /// <summary>
    /// Multiplier for exponential backoff (delay * multiplier per retry)
    /// </summary>
    public double ExponentialBackoffMultiplier { get; set; } = 2.0;

    /// <summary>
    /// Whether to sync all pending entities at once or individually
    /// </summary>
    public bool BatchSync { get; set; } = true;

    /// <summary>
    /// Maximum entities to sync in a single batch
    /// </summary>
    public int BatchSize { get; set; } = 50;

    /// <summary>
    /// Whether to automatically resolve conflicts using local-first strategy
    /// </summary>
    public bool AutoResolveConflicts { get; set; } = true;

    /// <summary>
    /// Strategy for conflict resolution: "local-first", "remote-first", "manual"
    /// </summary>
    public string ConflictResolutionStrategy { get; set; } = "local-first";
}

/// <summary>
/// Manages synchronization between local SQLite and remote cloud storage.
/// Implements local-first sync with conflict detection and exponential backoff retry logic.
/// </summary>
public interface ISyncManager
{
    /// <summary>
    /// Syncs a single notebook and all its notes to remote storage.
    /// </summary>
    Task<SyncResult<NotebookLocal>> SyncNotebookAsync(Guid notebookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Syncs a single note to remote storage.
    /// </summary>
    Task<SyncResult<NoteLocal>> SyncNoteAsync(Guid noteId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Syncs all pending notebooks and notes for a user.
    /// </summary>
    Task<IEnumerable<SyncResult<SystemBaseLocal>>> SyncAllPendingAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Syncs all notebooks that have unsynchronized notes.
    /// </summary>
    Task<IEnumerable<SyncResult<NotebookLocal>>> SyncNotebooksWithUnsyncedNotesAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets entities with sync failures.
    /// </summary>
    Task<IEnumerable<SystemBaseLocal>> GetFailedSyncEntitiesAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets entities with conflicts.
    /// </summary>
    Task<IEnumerable<SystemBaseLocal>> GetConflictedEntitiesAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resolves a conflict for a specific entity.
    /// </summary>
    Task<SyncResult<SystemBaseLocal>> ResolveConflictAsync(Guid entityId, string strategy, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retries sync for failed entities.
    /// </summary>
    Task<IEnumerable<SyncResult<SystemBaseLocal>>> RetryFailedSyncAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets current sync statistics for a user.
    /// </summary>
    Task<SyncStatistics> GetSyncStatisticsAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets sync state (used for testing or force re-sync).
    /// </summary>
    Task ResetSyncStateAsync(Guid entityId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Statistics about current sync state.
/// </summary>
public class SyncStatistics
{
    public int TotalEntities { get; set; }
    public int PendingSyncCount { get; set; }
    public int SyncedCount { get; set; }
    public int FailedSyncCount { get; set; }
    public int ConflictCount { get; set; }
    public DateTime? LastSuccessfulSync { get; set; }
    public DateTime? LastFailedSync { get; set; }
    public TimeSpan? AverageSyncDuration { get; set; }
}

/// <summary>
/// Base implementation of ISyncManager.
/// Subclasses will implement specific sync logic for remote storage (cloud, API, etc).
/// </summary>
public abstract class SyncManagerBase : ISyncManager
{
    protected readonly ILogger<SyncManagerBase> _logger;
    protected readonly SyncConfiguration _config;

    public SyncManagerBase(ILogger<SyncManagerBase> logger, SyncConfiguration? config = null)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _config = config ?? new SyncConfiguration();
    }

    public abstract Task<SyncResult<NotebookLocal>> SyncNotebookAsync(Guid notebookId, CancellationToken cancellationToken = default);

    public abstract Task<SyncResult<NoteLocal>> SyncNoteAsync(Guid noteId, CancellationToken cancellationToken = default);

    public abstract Task<IEnumerable<SyncResult<SystemBaseLocal>>> SyncAllPendingAsync(Guid idEnte, CancellationToken cancellationToken = default);

    public abstract Task<IEnumerable<SyncResult<NotebookLocal>>> SyncNotebooksWithUnsyncedNotesAsync(Guid idEnte, CancellationToken cancellationToken = default);

    public abstract Task<IEnumerable<SystemBaseLocal>> GetFailedSyncEntitiesAsync(Guid idEnte, CancellationToken cancellationToken = default);

    public abstract Task<IEnumerable<SystemBaseLocal>> GetConflictedEntitiesAsync(Guid idEnte, CancellationToken cancellationToken = default);

    public abstract Task<SyncResult<SystemBaseLocal>> ResolveConflictAsync(Guid entityId, string strategy, CancellationToken cancellationToken = default);

    public abstract Task<IEnumerable<SyncResult<SystemBaseLocal>>> RetryFailedSyncAsync(Guid idEnte, CancellationToken cancellationToken = default);

    public abstract Task<SyncStatistics> GetSyncStatisticsAsync(Guid idEnte, CancellationToken cancellationToken = default);

    public abstract Task ResetSyncStateAsync(Guid entityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Helper method for exponential backoff retry strategy.
    /// </summary>
    protected async Task<T> RetryWithBackoffAsync<T>(Func<Task<T>> operation, int maxAttempts, int initialDelayMs)
    {
        int delayMs = initialDelayMs;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                _logger.LogWarning("Attempt {Attempt} failed, retrying in {DelayMs}ms. Error: {Error}", 
                    attempt, delayMs, ex.Message);
                await Task.Delay(delayMs);
                delayMs = (int)(delayMs * _config.ExponentialBackoffMultiplier);
            }
        }

        throw new InvalidOperationException($"Operation failed after {maxAttempts} attempts");
    }
}
