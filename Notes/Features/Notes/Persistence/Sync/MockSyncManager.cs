namespace Features.Notes.Persistence.Sync;

using Microsoft.Extensions.Logging;
using Features.Notes.Models.Local;
using Features.Notes.Persistence.Repositories;

/// <summary>
/// Mock implementation of ISyncManager for local testing.
/// Simulates sync operations without actual remote storage.
/// Used during development before cloud integration is ready.
/// </summary>
public class MockSyncManager : SyncManagerBase
{
    private readonly ILocalNotebookRepository _notebookRepository;
    private readonly ILocalNoteRepository _noteRepository;

    public MockSyncManager(
        ILocalNotebookRepository notebookRepository,
        ILocalNoteRepository noteRepository,
        ILogger<MockSyncManager> logger,
        SyncConfiguration? config = null)
        : base(logger, config)
    {
        _notebookRepository = notebookRepository ?? throw new ArgumentNullException(nameof(notebookRepository));
        _noteRepository = noteRepository ?? throw new ArgumentNullException(nameof(noteRepository));
    }

    public override async Task<SyncResult<NotebookLocal>> SyncNotebookAsync(Guid notebookId, CancellationToken cancellationToken = default)
    {
        try
        {
            var notebook = await _notebookRepository.GetByIdAsync(notebookId, cancellationToken);
            if (notebook == null)
                return SyncResult<NotebookLocal>.Failure($"Notebook {notebookId} not found");

            if (!notebook.IsDirty)
            {
                _logger.LogInformation("Notebook {NotebookId} already synced, skipping", notebookId);
                return SyncResult<NotebookLocal>.Success(notebook);
            }

            notebook.IsSyncing = true;
            await _notebookRepository.UpdateAsync(notebook, cancellationToken);

            // Simulate network delay
            await Task.Delay(100, cancellationToken);

            // Mock: Mark as synced (would call remote API in real implementation)
            var remoteVersion = notebook.Version;
            var remoteModifiedAt = notebook.ModifiedAt ?? DateTime.UtcNow;

            await _notebookRepository.MarkAsSyncedAsync(notebookId, remoteVersion, remoteModifiedAt, cancellationToken);

            notebook = (await _notebookRepository.GetByIdAsync(notebookId, cancellationToken))!;

            _logger.LogInformation("Notebook {NotebookId} synced successfully", notebookId);
            return SyncResult<NotebookLocal>.Success(notebook, remoteVersion);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing notebook {NotebookId}", notebookId);
            await _notebookRepository.MarkSyncFailedAsync(notebookId, ex.Message, cancellationToken);
            return SyncResult<NotebookLocal>.Failure($"Sync failed: {ex.Message}");
        }
    }

    public override async Task<SyncResult<NoteLocal>> SyncNoteAsync(Guid noteId, CancellationToken cancellationToken = default)
    {
        try
        {
            var note = await _noteRepository.GetByIdAsync(noteId, cancellationToken);
            if (note == null)
                return SyncResult<NoteLocal>.Failure($"Note {noteId} not found");

            if (!note.IsDirty)
            {
                _logger.LogInformation("Note {NoteId} already synced, skipping", noteId);
                return SyncResult<NoteLocal>.Success(note);
            }

            note.IsSyncing = true;
            await _noteRepository.UpdateAsync(note, cancellationToken);

            // Simulate network delay
            await Task.Delay(100, cancellationToken);

            // Mock: Mark as synced (would call remote API in real implementation)
            var remoteVersion = note.Version;
            var remoteModifiedAt = note.ModifiedAt ?? DateTime.UtcNow;

            await _noteRepository.MarkAsSyncedAsync(noteId, remoteVersion, remoteModifiedAt, cancellationToken);

            note = (await _noteRepository.GetByIdAsync(noteId, cancellationToken))!;

            _logger.LogInformation("Note {NoteId} synced successfully", noteId);
            return SyncResult<NoteLocal>.Success(note, remoteVersion);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing note {NoteId}", noteId);
            await _noteRepository.MarkSyncFailedAsync(noteId, ex.Message, cancellationToken);
            return SyncResult<NoteLocal>.Failure($"Sync failed: {ex.Message}");
        }
    }

    public override async Task<IEnumerable<SyncResult<SystemBaseLocal>>> SyncAllPendingAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        var results = new List<SyncResult<SystemBaseLocal>>();

        try
        {
            // Sync all pending notebooks
            var notebooks = await _notebookRepository.GetPendingSyncAsync(idEnte, cancellationToken);
            foreach (var notebook in notebooks)
            {
                var result = await SyncNotebookAsync(notebook.Id, cancellationToken);
                results.Add((SyncResult<SystemBaseLocal>)(object)result);
            }

            // Sync all pending notes
            var notes = await _noteRepository.GetPendingSyncAsync(idEnte, cancellationToken);
            foreach (var note in notes)
            {
                var result = await SyncNoteAsync(note.Id, cancellationToken);
                results.Add((SyncResult<SystemBaseLocal>)(object)result);
            }

            _logger.LogInformation("Synced {Count} pending entities for tenant {IdEnte}", results.Count, idEnte);
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing all pending entities for tenant {IdEnte}", idEnte);
            return results;
        }
    }

    public override async Task<IEnumerable<SyncResult<NotebookLocal>>> SyncNotebooksWithUnsyncedNotesAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        var results = new List<SyncResult<NotebookLocal>>();

        try
        {
            var notebooks = await _notebookRepository.GetWithUnsyncedNotesAsync(idEnte, cancellationToken);
            foreach (var notebook in notebooks)
            {
                var result = await SyncNotebookAsync(notebook.Id, cancellationToken);
                results.Add(result);

                // Also sync all notes in the notebook
                if (notebook.Notes != null)
                {
                    foreach (var note in notebook.Notes.Where(n => n.IsDirty))
                    {
                        await SyncNoteAsync(note.Id, cancellationToken);
                    }
                }
            }

            _logger.LogInformation("Synced {Count} notebooks with unsynced notes for tenant {IdEnte}", results.Count, idEnte);
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing notebooks with unsynced notes for tenant {IdEnte}", idEnte);
            return results;
        }
    }

    public override async Task<IEnumerable<SystemBaseLocal>> GetFailedSyncEntitiesAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var failedNotebooks = await _notebookRepository.GetFailedSyncAsync(idEnte, cancellationToken);
            var failedNotes = await _noteRepository.GetFailedSyncAsync(idEnte, cancellationToken);

            var result = new List<SystemBaseLocal>();
            result.AddRange(failedNotebooks);
            result.AddRange(failedNotes);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving failed sync entities for tenant {IdEnte}", idEnte);
            return Enumerable.Empty<SystemBaseLocal>();
        }
    }

    public override async Task<IEnumerable<SystemBaseLocal>> GetConflictedEntitiesAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var conflictedNotebooks = await _notebookRepository.GetConflictedAsync(idEnte, cancellationToken);
            var conflictedNotes = await _noteRepository.GetConflictedAsync(idEnte, cancellationToken);

            var result = new List<SystemBaseLocal>();
            result.AddRange(conflictedNotebooks);
            result.AddRange(conflictedNotes);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving conflicted entities for tenant {IdEnte}", idEnte);
            return Enumerable.Empty<SystemBaseLocal>();
        }
    }

    public override async Task<SyncResult<SystemBaseLocal>> ResolveConflictAsync(Guid entityId, string strategy, CancellationToken cancellationToken = default)
    {
        try
        {
            // Try notebook first
            var notebook = await _notebookRepository.GetByIdAsync(entityId, cancellationToken);
            if (notebook != null && notebook.SyncState == "Conflict")
            {
                // Apply resolution strategy
                if (strategy == "local-first")
                {
                    notebook.IsDirty = true;
                    notebook.SyncState = "Modified";
                }
                else if (strategy == "remote-first")
                {
                    // Reset to synced (remote wins)
                    notebook.IsDirty = false;
                    notebook.SyncState = "Synced";
                }

                var updated = await _notebookRepository.UpdateAsync(notebook, cancellationToken);
                return SyncResult<SystemBaseLocal>.Success(updated);
            }

            // Try note
            var note = await _noteRepository.GetByIdAsync(entityId, cancellationToken);
            if (note != null && note.SyncState == "Conflict")
            {
                // Apply resolution strategy
                if (strategy == "local-first")
                {
                    note.IsDirty = true;
                    note.SyncState = "Modified";
                }
                else if (strategy == "remote-first")
                {
                    // Reset to synced (remote wins)
                    note.IsDirty = false;
                    note.SyncState = "Synced";
                }

                var updated = await _noteRepository.UpdateAsync(note, cancellationToken);
                return SyncResult<SystemBaseLocal>.Success(updated);
            }

            return SyncResult<SystemBaseLocal>.Failure($"Entity {entityId} not found or no conflict");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resolving conflict for entity {EntityId}", entityId);
            return SyncResult<SystemBaseLocal>.Failure($"Error: {ex.Message}");
        }
    }

    public override async Task<IEnumerable<SyncResult<SystemBaseLocal>>> RetryFailedSyncAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        var results = new List<SyncResult<SystemBaseLocal>>();

        try
        {
            var failedEntities = await GetFailedSyncEntitiesAsync(idEnte, cancellationToken);
            foreach (var entity in failedEntities)
            {
                if (entity is NotebookLocal notebook)
                    {
                        var result = await SyncNotebookAsync(notebook.Id, cancellationToken);
                        results.Add((SyncResult<SystemBaseLocal>)(object)result);
                    }
                    else if (entity is NoteLocal note)
                    {
                        var result = await SyncNoteAsync(note.Id, cancellationToken);
                        results.Add((SyncResult<SystemBaseLocal>)(object)result);
                    }
            }

            _logger.LogInformation("Retried {Count} failed syncs for tenant {IdEnte}", results.Count, idEnte);
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrying failed syncs for tenant {IdEnte}", idEnte);
            return results;
        }
    }

    public override async Task<SyncStatistics> GetSyncStatisticsAsync(Guid idEnte, CancellationToken cancellationToken = default)
    {
        try
        {
            var allNotebooks = await _notebookRepository.GetAllIncludingDeletedAsync(idEnte, cancellationToken);
            var allNotes = await _noteRepository.GetAllIncludingDeletedAsync(idEnte, cancellationToken);

            var pendingSync = allNotebooks.Where(n => n.IsDirty).Count() + allNotes.Where(n => n.IsDirty).Count();
            var synced = allNotebooks.Where(n => n.SyncState == "Synced").Count() + allNotes.Where(n => n.SyncState == "Synced").Count();
            var failed = allNotebooks.Where(n => n.SyncState == "Failed").Count() + allNotes.Where(n => n.SyncState == "Failed").Count();
            var conflicts = allNotebooks.Where(n => n.SyncState == "Conflict").Count() + allNotes.Where(n => n.SyncState == "Conflict").Count();

            var lastSuccessfulSync = allNotebooks.Concat(allNotes as IEnumerable<SystemBaseLocal>)
                .Where(e => e.LastSyncedAt.HasValue)
                .Max(e => e.LastSyncedAt);

            var lastFailedSync = allNotebooks.Concat(allNotes as IEnumerable<SystemBaseLocal>)
                .Where(e => e.LastSyncFailedAt.HasValue)
                .Max(e => e.LastSyncFailedAt);

            return new SyncStatistics
            {
                TotalEntities = allNotebooks.Count() + allNotes.Count(),
                PendingSyncCount = pendingSync,
                SyncedCount = synced,
                FailedSyncCount = failed,
                ConflictCount = conflicts,
                LastSuccessfulSync = lastSuccessfulSync,
                LastFailedSync = lastFailedSync
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sync statistics for tenant {IdEnte}", idEnte);
            return new SyncStatistics();
        }
    }

    public override async Task ResetSyncStateAsync(Guid entityId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Try notebook first
            var notebook = await _notebookRepository.GetByIdAsync(entityId, cancellationToken);
            if (notebook != null)
            {
                notebook.SyncState = "Created";
                notebook.IsDirty = true;
                notebook.LastSyncedAt = null;
                notebook.LastSyncFailedAt = null;
                notebook.LastSyncError = null;
                notebook.SyncAttempts = 0;
                await _notebookRepository.UpdateAsync(notebook, cancellationToken);
                return;
            }

            // Try note
            var note = await _noteRepository.GetByIdAsync(entityId, cancellationToken);
            if (note != null)
            {
                note.SyncState = "Created";
                note.IsDirty = true;
                note.LastSyncedAt = null;
                note.LastSyncFailedAt = null;
                note.LastSyncError = null;
                note.SyncAttempts = 0;
                await _noteRepository.UpdateAsync(note, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting sync state for entity {EntityId}", entityId);
        }
    }
}

