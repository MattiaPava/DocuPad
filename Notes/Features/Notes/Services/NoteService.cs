namespace Features.Notes.Services;

using Features.Notes.Models;
using Features.Notes.Repositories;
using Shared.Infrastructure.Services.Logging;

/// <summary>
/// Production implementation of note service
/// </summary>
public class NoteService : INoteService
{
    private readonly INotebookRepository _notebookRepository;
    private readonly INoteRepository _noteRepository;
    private readonly ILoggerService _logger;

    public NoteService(
        INotebookRepository notebookRepository,
        INoteRepository noteRepository,
        ILoggerService logger)
    {
        _notebookRepository = notebookRepository;
        _noteRepository = noteRepository;
        _logger = logger;
    }

    // ==================== Notebook Operations ====================

    public async Task<IEnumerable<Notebook>> GetNotebooksAsync(Guid userId)
    {
        try
        {
            return await _notebookRepository.GetOrderedNotebooksAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting notebooks for user {userId}: {ex.Message}");
            throw;
        }
    }

    public async Task<Notebook?> GetNotebookAsync(Guid notebookId)
    {
        try
        {
            var notebook = await _notebookRepository.GetByIdAsync(notebookId);
            return notebook?.IsDeleted == false ? notebook : null;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting notebook {notebookId}: {ex.Message}");
            throw;
        }
    }

    public async Task<Notebook> CreateNotebookAsync(Notebook notebook)
    {
        try
        {
            // Validate notebook
            ValidateNotebook(notebook);

            // Check for duplicate name
            if (await _notebookRepository.NotebookNameExistsAsync(notebook.IdEnte, notebook.Name))
            {
                throw new InvalidOperationException($"A notebook with name '{notebook.Name}' already exists.");
            }

            // Set initial values
            notebook.Id = Guid.NewGuid();
            notebook.CreatedAt = DateTime.UtcNow;
            notebook.IsDeleted = false;

            // Add to repository
            var created = await _notebookRepository.AddAsync(notebook);
            await _notebookRepository.SaveChangesAsync();

            _logger.LogInfo($"Notebook '{notebook.Name}' created with ID {created.Id}");
            return created;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating notebook: {ex.Message}");
            throw;
        }
    }

    public async Task UpdateNotebookAsync(Notebook notebook)
    {
        try
        {
            ValidateNotebook(notebook);

            // Check for duplicate name (excluding current notebook)
            if (await _notebookRepository.NotebookNameExistsAsync(notebook.IdEnte, notebook.Name, notebook.Id))
            {
                throw new InvalidOperationException($"A notebook with name '{notebook.Name}' already exists.");
            }

            notebook.ModifiedAt = DateTime.UtcNow;
            await _notebookRepository.UpdateAsync(notebook);
            await _notebookRepository.SaveChangesAsync();

            _logger.LogInfo($"Notebook {notebook.Id} updated");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating notebook {notebook.Id}: {ex.Message}");
            throw;
        }
    }

    public async Task DeleteNotebookAsync(Guid notebookId, Guid userId)
    {
        try
        {
            var notebook = await _notebookRepository.GetByIdAsync(notebookId);
            if (notebook == null)
            {
                throw new InvalidOperationException($"Notebook {notebookId} not found");
            }

            // Soft delete
            notebook.IsDeleted = true;
            notebook.DeletedAt = DateTime.UtcNow;
            notebook.DeletedById = userId;

            await _notebookRepository.UpdateAsync(notebook);
            await _notebookRepository.SaveChangesAsync();

            _logger.LogInfo($"Notebook {notebookId} deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting notebook {notebookId}: {ex.Message}");
            throw;
        }
    }

    // ==================== Note Operations ====================

    public async Task<IEnumerable<Note>> GetNotesByNotebookAsync(Guid notebookId)
    {
        try
        {
            return await _noteRepository.GetNotesByNotebookAsync(notebookId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting notes for notebook {notebookId}: {ex.Message}");
            throw;
        }
    }

    public async Task<Note?> GetNoteAsync(Guid noteId)
    {
        try
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            return note?.IsDeleted == false ? note : null;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting note {noteId}: {ex.Message}");
            throw;
        }
    }

    public async Task<Note> CreateNoteAsync(Note note)
    {
        try
        {
            ValidateNote(note);

            // Verify notebook exists
            var notebook = await _notebookRepository.GetByIdAsync(note.NotebookId);
            if (notebook == null || notebook.IsDeleted)
            {
                throw new InvalidOperationException($"Notebook {note.NotebookId} not found or deleted");
            }

            // Set initial values
            note.Id = Guid.NewGuid();
            note.CreatedAt = DateTime.UtcNow;
            note.IsDeleted = false;
            note.LastAccessedAt = DateTime.UtcNow;

            var created = await _noteRepository.AddAsync(note);
            await _noteRepository.SaveChangesAsync();

            // Update notebook note count
            notebook.NoteCount = (await _noteRepository.GetNotesByNotebookAsync(notebook.Id)).Count();
            await _notebookRepository.UpdateAsync(notebook);
            await _notebookRepository.SaveChangesAsync();

            _logger.LogInfo($"Note '{note.Title}' created with ID {created.Id}");
            return created;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating note: {ex.Message}");
            throw;
        }
    }

    public async Task UpdateNoteAsync(Note note)
    {
        try
        {
            ValidateNote(note);

            var existingNote = await _noteRepository.GetByIdAsync(note.Id);
            if (existingNote == null)
            {
                throw new InvalidOperationException($"Note {note.Id} not found");
            }

            note.ModifiedAt = DateTime.UtcNow;
            note.LastAccessedAt = DateTime.UtcNow;

            await _noteRepository.UpdateAsync(note);
            await _noteRepository.SaveChangesAsync();

            _logger.LogInfo($"Note {note.Id} updated");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating note {note.Id}: {ex.Message}");
            throw;
        }
    }

    public async Task DeleteNoteAsync(Guid noteId, Guid userId)
    {
        try
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            if (note == null)
            {
                throw new InvalidOperationException($"Note {noteId} not found");
            }

            // Soft delete
            note.IsDeleted = true;
            note.DeletedAt = DateTime.UtcNow;
            note.DeletedById = userId;

            await _noteRepository.UpdateAsync(note);
            await _noteRepository.SaveChangesAsync();

            // Update notebook count
            var notebook = await _notebookRepository.GetByIdAsync(note.NotebookId);
            if (notebook != null)
            {
                notebook.NoteCount = (await _noteRepository.GetNotesByNotebookAsync(notebook.Id)).Count();
                await _notebookRepository.UpdateAsync(notebook);
                await _notebookRepository.SaveChangesAsync();
            }

            _logger.LogInfo($"Note {noteId} deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting note {noteId}: {ex.Message}");
            throw;
        }
    }

    // ==================== Query Operations ====================

    public async Task<IEnumerable<Note>> GetPinnedNotesAsync(Guid userId)
    {
        try
        {
            return await _noteRepository.GetPinnedNotesAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting pinned notes for user {userId}: {ex.Message}");
            throw;
        }
    }

    public async Task<IEnumerable<Note>> GetCompletedNotesAsync(Guid userId)
    {
        try
        {
            return await _noteRepository.GetCompletedNotesAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting completed notes for user {userId}: {ex.Message}");
            throw;
        }
    }

    public async Task<IEnumerable<Note>> SearchNotesAsync(Guid userId, string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Enumerable.Empty<Note>();
            }

            return await _noteRepository.SearchNotesAsync(userId, searchTerm.Trim());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error searching notes for user {userId}: {ex.Message}");
            throw;
        }
    }

    public async Task<IEnumerable<Note>> GetNotesByTagAsync(Guid userId, string tag)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                return Enumerable.Empty<Note>();
            }

            return await _noteRepository.GetNotesByTagAsync(userId, tag.Trim());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting notes by tag for user {userId}: {ex.Message}");
            throw;
        }
    }

    public async Task<IEnumerable<Note>> GetOverdueNotesAsync(Guid userId)
    {
        try
        {
            return await _noteRepository.GetOverdueNotesAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting overdue notes for user {userId}: {ex.Message}");
            throw;
        }
    }

    public async Task ArchiveNotesAsync(List<Guid> noteIds, Guid userId)
    {
        try
        {
            await _noteRepository.ArchiveNotesAsync(noteIds, userId);
            _logger.LogInfo($"Archived {noteIds.Count} notes for user {userId}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error archiving notes for user {userId}: {ex.Message}");
            throw;
        }
    }

    // ==================== Validation ====================

    private void ValidateNotebook(Notebook notebook)
    {
        if (string.IsNullOrWhiteSpace(notebook.Name))
        {
            throw new ArgumentException("Notebook name is required");
        }

        if (notebook.Name.Length > 255)
        {
            throw new ArgumentException("Notebook name cannot exceed 255 characters");
        }

        if (notebook.Description?.Length > 1000)
        {
            throw new ArgumentException("Notebook description cannot exceed 1000 characters");
        }
    }

    private void ValidateNote(Note note)
    {
        if (string.IsNullOrWhiteSpace(note.Title))
        {
            throw new ArgumentException("Note title is required");
        }

        if (note.Title.Length > 500)
        {
            throw new ArgumentException("Note title cannot exceed 500 characters");
        }

        if (note.Content.Length > 50000)
        {
            throw new ArgumentException("Note content cannot exceed 50000 characters");
        }

        if (note.NotebookId == Guid.Empty)
        {
            throw new ArgumentException("Note must be associated with a notebook");
        }
    }
}
