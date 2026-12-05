namespace Features.Notes.Persistence.Repositories;

/// <summary>
/// Generic repository interface for local entities with sync support.
/// Provides common CRUD and query operations for entities with hybrid persistence.
/// </summary>
/// <typeparam name="T">Entity type (e.g., NotebookLocal, NoteLocal)</typeparam>
public interface ILocalRepository<T> where T : class
{
    // ========== CRUD OPERATIONS ==========

    /// <summary>
    /// Gets entity by ID from local database.
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active (non-deleted) entities for a user.
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all entities including soft-deleted ones.
    /// </summary>
    Task<IEnumerable<T>> GetAllIncludingDeletedAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new entity in local database.
    /// </summary>
    Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates multiple entities in a single transaction.
    /// </summary>
    Task<IEnumerable<T>> CreateBulkAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity in local database.
    /// </summary>
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates multiple entities in a single transaction.
    /// </summary>
    Task<IEnumerable<T>> UpdateBulkAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes entity (soft delete - marks IsDeleted = true).
    /// </summary>
    Task<bool> DeleteAsync(Guid id, Guid deletedById, CancellationToken cancellationToken = default);

    /// <summary>
    /// Hard deletes entity from database (permanent removal).
    /// Only used during sync confirmation or cleanup.
    /// </summary>
    Task<bool> HardDeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // ========== SYNC OPERATIONS ==========

    /// <summary>
    /// Gets all entities that need to be synced (IsDirty = true or SyncState indicates change).
    /// </summary>
    Task<IEnumerable<T>> GetPendingSyncAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets entities with sync failures that should be retried.
    /// </summary>
    Task<IEnumerable<T>> GetFailedSyncAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets entities marked as "Conflict" state.
    /// </summary>
    Task<IEnumerable<T>> GetConflictedAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates sync metadata after successful sync.
    /// </summary>
    Task MarkAsSyncedAsync(Guid id, int remoteVersion, DateTime remoteModifiedAt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates sync metadata after failed sync attempt.
    /// </summary>
    Task MarkSyncFailedAsync(Guid id, string errorMessage, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks entity as having conflict with remote.
    /// </summary>
    Task MarkConflictAsync(Guid id, int remoteVersion, DateTime remoteModifiedAt, CancellationToken cancellationToken = default);

    // ========== QUERY OPERATIONS ==========

    /// <summary>
    /// Counts all active entities for a user.
    /// </summary>
    Task<int> CountAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if entity exists in local database.
    /// </summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches entities by predicate.
    /// </summary>
    Task<IEnumerable<T>> SearchAsync(Guid idEnte, Func<T, bool> predicate, CancellationToken cancellationToken = default);

    // ========== TRANSACTION OPERATIONS ==========

    /// <summary>
    /// Begins a local database transaction.
    /// </summary>
    Task<IAsyncDisposable> BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits current transaction.
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back current transaction.
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
