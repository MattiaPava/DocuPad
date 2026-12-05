namespace Features.Notes.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core.Enums;
using Features.Notes.Persistence.LocalDb;
using Features.Notes.Models.Local;

/// <summary>
/// Repository for local Note persistence.
/// Provides specific queries for note-related operations and filtering.
/// </summary>
public interface ILocalNoteRepository : ILocalRepository<NoteLocal>
{
    /// <summary>
    /// Gets all notes for a specific notebook.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetByNotebookAsync(Guid notebookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all pinned notes for a user.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetPinnedAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all notes with a specific status.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetByStatusAsync(Guid idEnte, NoteStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all notes with a specific priority.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetByPriorityAsync(Guid idEnte, NotePriority priority, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all overdue notes (past due date and not completed).
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetOverdueAsync(Guid idEnte, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notes due within a specific date range.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetDueWithinAsync(Guid idEnte, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notes with a specific tag.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetByTagAsync(Guid idEnte, string tag, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notes with a specific category.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetByCategoryAsync(Guid idEnte, NoteCategory category, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches notes by title or content.
    /// </summary>
    Task<IEnumerable<NoteLocal>> SearchAsync(Guid idEnte, string searchTerm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all notes with unsynchronized changes in a specific notebook.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetUnsyncedByNotebookAsync(Guid notebookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all notes created since a specific date.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetCreatedSinceAsync(Guid idEnte, DateTime since, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all notes modified since a specific date.
    /// </summary>
    Task<IEnumerable<NoteLocal>> GetModifiedSinceAsync(Guid idEnte, DateTime since, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets note count by status for a user.
    /// </summary>
    Task<Dictionary<NoteStatus, int>> GetCountByStatusAsync(Guid idEnte, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementation of ILocalNoteRepository using Entity Framework Core.
/// </summary>
public class LocalNoteRepository : LocalRepositoryBase<NoteLocal>, ILocalNoteRepository
{
    public LocalNoteRepository(LocalDbContext context, ILogger<LocalNoteRepository> logger)
        : base(context, logger)
    {
    }

    public async Task<IEnumerable<NoteLocal>> GetByNotebookAsync(Guid notebookId, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.NotebookId == notebookId && !n.IsDeleted)
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes for notebook: {NotebookId}", notebookId);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetPinnedAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && n.IsPinned && !n.IsDeleted)
                .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pinned notes for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetByStatusAsync(Guid idEnte, NoteStatus status, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && n.Status == status && !n.IsDeleted)
                .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes by status for tenant: {IdEnte}, status: {Status}", idEnte, status);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetByPriorityAsync(Guid idEnte, NotePriority priority, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && n.Priority == priority && !n.IsDeleted)
                .OrderByDescending(n => n.Priority)
                .ThenByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes by priority for tenant: {IdEnte}, priority: {Priority}", idEnte, priority);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetOverdueAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var now = DateTime.UtcNow;
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && 
                    n.DueDate != null && 
                    n.DueDate < now && 
                    n.Status != NoteStatus.Archived && 
                    !n.IsDeleted)
                .OrderBy(n => n.DueDate)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving overdue notes for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetDueWithinAsync(Guid idEnte, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && 
                    n.DueDate != null && 
                    n.DueDate >= startDate && 
                    n.DueDate <= endDate && 
                    !n.IsDeleted)
                .OrderBy(n => n.DueDate)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes due within range for tenant: {IdEnte}", idEnte);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetByTagAsync(Guid idEnte, string tag, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tag)) return Enumerable.Empty<NoteLocal>();

        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && n.Tags.Contains(tag) && !n.IsDeleted)
                .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes by tag for tenant: {IdEnte}, tag: {Tag}", idEnte, tag);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetByCategoryAsync(Guid idEnte, NoteCategory category, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && n.Category == category && !n.IsDeleted)
                .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes by category for tenant: {IdEnte}, category: {Category}", idEnte, category);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> SearchAsync(Guid idEnte, string searchTerm, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm)) 
            return await GetAllAsync(idEnte, cancellationToken);

        try
        {
            var searchLower = searchTerm.ToLower();
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && !n.IsDeleted && 
                    (n.Title.ToLower().Contains(searchLower) || 
                     n.Content.ToLower().Contains(searchLower)))
                .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching notes for tenant: {IdEnte}, searchTerm: {SearchTerm}", idEnte, searchTerm);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetUnsyncedByNotebookAsync(Guid notebookId, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.NotebookId == notebookId && n.IsDirty)
                .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving unsynced notes for notebook: {NotebookId}", notebookId);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetCreatedSinceAsync(Guid idEnte, DateTime since, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && n.CreatedAt >= since && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes created since {Since} for tenant: {IdEnte}", since, idEnte);
            throw;
        }
    }

    public async Task<IEnumerable<NoteLocal>> GetModifiedSinceAsync(Guid idEnte, DateTime since, CancellationToken cancellationToken = default)
    {
        try
        {
            var notes = await _dbSet
                .Where(n => n.IdEnte == idEnte && (n.ModifiedAt ?? n.CreatedAt) >= since && !n.IsDeleted)
                .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
                .ToListAsync(cancellationToken);
            return notes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notes modified since {Since} for tenant: {IdEnte}", since, idEnte);
            throw;
        }
    }

    public async Task<Dictionary<NoteStatus, int>> GetCountByStatusAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var counts = await _dbSet
                .Where(n => n.IdEnte == idEnte && !n.IsDeleted)
                .GroupBy(n => n.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var result = new Dictionary<NoteStatus, int>();
            foreach (var item in counts)
            {
                result[item.Status] = item.Count;
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting note count by status for tenant: {IdEnte}", idEnte);
            throw;
        }
    }
}
