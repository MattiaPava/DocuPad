namespace Features.Notes.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Features.Notes.Persistence.LocalDb;
using Features.Notes.Models.Local;

/// <summary>
/// Generic repository implementation for local SQLite persistence.
/// Provides common CRUD and sync operations using Entity Framework Core.
/// </summary>
/// <typeparam name="T">Entity type (must derive from SystemBaseLocal)</typeparam>
public abstract class LocalRepositoryBase<T> : ILocalRepository<T> where T : SystemBaseLocal
{
    protected readonly LocalDbContext _context;
    protected readonly ILogger<LocalRepositoryBase<T>> _logger;
    protected readonly DbSet<T> _dbSet;

    public LocalRepositoryBase(LocalDbContext context, ILogger<LocalRepositoryBase<T>> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbSet = context.Set<T>();

        // Guarantees the local schema exists before the first repository query.
        // Existing databases are preserved by EnsureCreated.
        _context.Database.EnsureCreated();
    }

    // ========== CRUD OPERATIONS ==========

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving entity by ID: {Id}", id);
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbSet
                .Where(e => e.IdEnte == idEnte && !e.IsDeleted)
                .ToListAsync(cancellationToken);
            return entities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all active entities for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> GetAllIncludingDeletedAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbSet
                .Where(e => e.IdEnte == idEnte)
                .ToListAsync(cancellationToken);
            return entities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all entities (including deleted) for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public virtual async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        try
        {
            entity.SyncState = "Created";
            entity.IsDirty = true;
            entity.CreatedAt = DateTime.UtcNow;

            await _dbSet.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Entity created with ID: {Id}", entity.Id);
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating entity");
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> CreateBulkAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        try
        {
            var entityList = entities.ToList();
            foreach (var entity in entityList)
            {
                entity.SyncState = "Created";
                entity.IsDirty = true;
                entity.CreatedAt = DateTime.UtcNow;
            }

            await _dbSet.AddRangeAsync(entityList, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Bulk created {Count} entities", entityList.Count);
            return entityList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating entities in bulk");
            throw;
        }
    }

    public virtual async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        try
        {
            var existingEntity = await _dbSet.FindAsync(new object[] { entity.Id }, cancellationToken: cancellationToken);
            if (existingEntity == null)
                throw new InvalidOperationException($"Entity with ID {entity.Id} not found");

            _context.Entry(existingEntity).CurrentValues.SetValues(entity);
            existingEntity.ModifiedAt = DateTime.UtcNow;
            existingEntity.IsDirty = true;
            existingEntity.SyncState = "Modified";

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Entity updated with ID: {Id}", entity.Id);
            return existingEntity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entity with ID: {Id}", entity.Id);
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> UpdateBulkAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        try
        {
            var entityList = entities.ToList();
            foreach (var entity in entityList)
            {
                var existingEntity = await _dbSet.FindAsync(new object[] { entity.Id }, cancellationToken: cancellationToken);
                if (existingEntity != null)
                {
                    _context.Entry(existingEntity).CurrentValues.SetValues(entity);
                    existingEntity.ModifiedAt = DateTime.UtcNow;
                    existingEntity.IsDirty = true;
                    existingEntity.SyncState = "Modified";
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Bulk updated {Count} entities", entityList.Count);
            return entityList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entities in bulk");
            throw;
        }
    }

    public virtual async Task<bool> DeleteAsync(Guid id, Guid deletedById, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
            if (entity == null) return false;

            entity.MarkDeleted(deletedById);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Entity soft-deleted with ID: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting entity with ID: {Id}", id);
            throw;
        }
    }

    public virtual async Task<bool> HardDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogWarning("Entity hard-deleted with ID: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error hard-deleting entity with ID: {Id}", id);
            throw;
        }
    }

    // ========== SYNC OPERATIONS ==========

    public virtual async Task<IEnumerable<T>> GetPendingSyncAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbSet
                .Where(e => e.IdEnte == idEnte && e.IsDirty)
                .ToListAsync(cancellationToken);
            return entities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending sync entities for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> GetFailedSyncAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbSet
                .Where(e => e.IdEnte == idEnte && e.SyncState == "Failed")
                .ToListAsync(cancellationToken);
            return entities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving failed sync entities for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> GetConflictedAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbSet
                .Where(e => e.IdEnte == idEnte && e.SyncState == "Conflict")
                .ToListAsync(cancellationToken);
            return entities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving conflicted entities for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public virtual async Task MarkAsSyncedAsync(Guid id, int remoteVersion, DateTime remoteModifiedAt, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
            if (entity == null)
                throw new InvalidOperationException($"Entity with ID {id} not found");

            entity.MarkSynced(remoteVersion, remoteModifiedAt);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Entity marked as synced with ID: {Id}, RemoteVersion: {RemoteVersion}", id, remoteVersion);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking entity as synced with ID: {Id}", id);
            throw;
        }
    }

    public virtual async Task MarkSyncFailedAsync(Guid id, string errorMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
            if (entity == null)
                throw new InvalidOperationException($"Entity with ID {id} not found");

            entity.MarkSyncFailed(errorMessage);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogWarning("Entity marked as sync failed with ID: {Id}, Error: {Error}", id, errorMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking entity as sync failed with ID: {Id}", id);
            throw;
        }
    }

    public virtual async Task MarkConflictAsync(Guid id, int remoteVersion, DateTime remoteModifiedAt, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
            if (entity == null)
                throw new InvalidOperationException($"Entity with ID {id} not found");

            entity.MarkConflict(remoteVersion, remoteModifiedAt);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogWarning("Entity marked as conflicted with ID: {Id}, RemoteVersion: {RemoteVersion}", id, remoteVersion);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking entity as conflicted with ID: {Id}", id);
            throw;
        }
    }

    // ========== QUERY OPERATIONS ==========

    public virtual async Task<int> CountAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var count = await _dbSet
                .Where(e => e.IdEnte == idEnte && !e.IsDeleted)
                .CountAsync(cancellationToken);
            return count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error counting entities for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var exists = await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking entity existence with ID: {Id}", id);
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> SearchAsync(Guid idEnte, Func<T, bool> predicate, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbSet
                .Where(e => e.IdEnte == idEnte && !e.IsDeleted)
                .ToListAsync(cancellationToken);

            return entities.Where(predicate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching entities for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    // ========== TRANSACTION OPERATIONS ==========

    public virtual async Task<IAsyncDisposable> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            _logger.LogInformation("Transaction started");
            return transaction;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error beginning transaction");
            throw;
        }
    }

    public virtual async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Database.CommitTransactionAsync(cancellationToken);
            _logger.LogInformation("Transaction committed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error committing transaction");
            throw;
        }
    }

    public virtual async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Database.RollbackTransactionAsync(cancellationToken);
            _logger.LogWarning("Transaction rolled back");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rolling back transaction");
            throw;
        }
    }
}
