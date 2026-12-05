namespace Features.Notes.Managers;

using Features.Notes.Models;
using Features.Notes.Services;
using Shared.Core.Exceptions;

/// <summary>
/// Manager for note business logic and orchestration
/// </summary>
public class NoteManager
{
    private readonly INoteService _noteService;

    public NoteManager(INoteService noteService)
    {
        _noteService = noteService;
    }

    /// <summary>
    /// Create a new notebook
    /// </summary>
    public async Task<Notebook> CreateNotebookAsync(Guid userId, Guid tenantId, string name, string? description = null, string? color = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new AppException("Notebook name cannot be empty");

        var notebook = new Notebook(tenantId, userId, name)
        {
            Description = description,
            Color = color ?? "#2196F3"
        };

        return await _noteService.CreateNotebookAsync(notebook);
    }

    /// <summary>
    /// Create a new note in a notebook
    /// </summary>
    public async Task<Note> CreateNoteAsync(Guid userId, Guid tenantId, Guid notebookId, string title, string content = "")
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new AppException("Note title cannot be empty");

        var note = new Note(tenantId, userId, notebookId, title)
        {
            Content = content
        };

        return await _noteService.CreateNoteAsync(note);
    }

    /// <summary>
    /// Update note with conflict resolution
    /// </summary>
    public async Task<Note> UpdateNoteAsync(Note note, Guid userId)
    {
        note.UpdateModification(userId);
        await _noteService.UpdateNoteAsync(note);
        return note;
    }

    /// <summary>
    /// Move note to another notebook
    /// </summary>
    public async Task MoveNoteAsync(Guid noteId, Guid targetNotebookId, Guid userId)
    {
        var note = await _noteService.GetNoteAsync(noteId);
        if (note == null)
            throw new AppException("Note not found");

        note.NotebookId = targetNotebookId;
        await UpdateNoteAsync(note, userId);
    }

    /// <summary>
    /// Duplicate a note
    /// </summary>
    public async Task<Note> DuplicateNoteAsync(Guid noteId, Guid userId)
    {
        var original = await _noteService.GetNoteAsync(noteId);
        if (original == null)
            throw new AppException("Note not found");

        var duplicate = new Note(original.IdEnte, userId, original.NotebookId, $"{original.Title} (Copy)")
        {
            Content = original.Content,
            Category = original.Category,
            Priority = original.Priority,
            Tags = original.Tags,
            BackgroundColor = original.BackgroundColor,
            IsMarkdown = original.IsMarkdown
        };

        return await _noteService.CreateNoteAsync(duplicate);
    }

    /// <summary>
    /// Get notes grouped by status
    /// </summary>
    public async Task<Dictionary<string, List<Note>>> GetNotesByStatusAsync(Guid userId)
    {
        var allNotes = await _noteService.GetPinnedNotesAsync(userId);

        return allNotes
            .GroupBy(n => n.Status.ToString())
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    /// <summary>
    /// Archive old notes (older than specified days)
    /// </summary>
    public async Task ArchiveOldNotesAsync(Guid userId, int days = 30)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);
        var allNotes = await _noteService.GetNotesByNotebookAsync(Guid.Empty);

        var oldNotes = allNotes
            .Where(n => n.ModifiedAt?.Date <= cutoffDate.Date && !n.IsDeleted)
            .Select(n => n.Id)
            .ToList();

        if (oldNotes.Any())
        {
            await _noteService.ArchiveNotesAsync(oldNotes, userId);
        }
    }
}
