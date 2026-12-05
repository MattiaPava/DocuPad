namespace Features.Notes.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Features.Notes.Persistence.LocalDb;
using Features.Notes.Models.Local;

/// <summary>
/// Repository for local Notebook persistence.
/// Provides specific queries for notebook-related operations.
/// </summary>
public interface ILocalNotebookRepository : ILocalRepository<NotebookLocal>
{
    /// <summary>
    /// Gets the default notebook for a user.
    /// </summary>
    Task<NotebookLocal?> GetDefaultAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all notebooks with their notes (eager loaded).
    /// </summary>
    Task<IEnumerable<NotebookLocal>> GetAllWithNotesAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notebooks ordered by display order.
    /// </summary>
    Task<IEnumerable<NotebookLocal>> GetOrderedAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches notebooks by name.
    /// </summary>
    Task<IEnumerable<NotebookLocal>> SearchByNameAsync(Guid idEnte, string searchTerm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notebooks with unsyncronized notes.
    /// </summary>
    Task<IEnumerable<NotebookLocal>> GetWithUnsyncedNotesAsync(Guid idEnte, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementation of ILocalNotebookRepository using Entity Framework Core.
/// </summary>
public class LocalNotebookRepository : LocalRepositoryBase<NotebookLocal>, ILocalNotebookRepository
{
    public LocalNotebookRepository(LocalDbContext context, ILogger<LocalNotebookRepository> logger)
        : base(context, logger)
    {
    }

    public async Task<NotebookLocal?> GetDefaultAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var notebook = await _dbSet
                .FirstOrDefaultAsync(n => n.IdEnte == idEnte && n.IsDefault && !n.IsDeleted, cancellationToken);
            return notebook;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving default notebook for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public async Task<IEnumerable<NotebookLocal>> GetAllWithNotesAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var notebooks = await _dbSet
                .Include(n => n.Notes)
                .Where(n => n.IdEnte == idEnte && !n.IsDeleted)
                .OrderBy(n => n.Order)
                .ToListAsync(cancellationToken);
            return notebooks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notebooks with notes for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public async Task<IEnumerable<NotebookLocal>> GetOrderedAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var notebooks = await _dbSet
                .Where(n => n.IdEnte == idEnte && !n.IsDeleted)
                .OrderBy(n => n.Order)
                .ThenBy(n => n.Name)
                .ToListAsync(cancellationToken);
            return notebooks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving ordered notebooks for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public async Task<IEnumerable<NotebookLocal>> SearchByNameAsync(Guid idEnte, string searchTerm, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm)) 
            return await GetOrderedAsync(idEnte, cancellationToken);

        try
        {
            var searchLower = searchTerm.ToLower();
            var notebooks = await _dbSet
                .Where(n => n.IdEnte == idEnte && !n.IsDeleted && 
                    n.Name.ToLower().Contains(searchLower))
                .OrderBy(n => n.Order)
                .ToListAsync(cancellationToken);
            return notebooks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching notebooks by name for tenant: {IdEnte}, searchTerm: {SearchTerm}", idEnte, searchTerm);
            throw;
        }
    }

    public async Task<IEnumerable<NotebookLocal>> GetWithUnsyncedNotesAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var notebooks = await _dbSet
                .Include(n => n.Notes.Where(n => n.IsDirty || n.SyncState != "Synced"))
                .Where(n => n.IdEnte == idEnte && !n.IsDeleted)
                .OrderBy(n => n.Order)
                .ToListAsync(cancellationToken);

            return notebooks.Where(n => n.IsDirty || n.Notes.Any());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notebooks with unsynced notes for tenant: {IdEnte}", idEnte);
            throw;
        }
    }
}
