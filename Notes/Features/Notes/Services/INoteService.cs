namespace Features.Notes.Services;

using Features.Notes.Models;

/// <summary>
/// Service interface for note operations (CRUD and business logic)
/// </summary>
public interface INoteService
{
    // Notebook operations
    Task<IEnumerable<Notebook>> GetNotebooksAsync(Guid userId);
    Task<Notebook?> GetNotebookAsync(Guid notebookId);
    Task<Notebook> CreateNotebookAsync(Notebook notebook);
    Task UpdateNotebookAsync(Notebook notebook);
    Task DeleteNotebookAsync(Guid notebookId, Guid userId);

    // Note operations
    Task<IEnumerable<Note>> GetNotesByNotebookAsync(Guid notebookId);
    Task<Note?> GetNoteAsync(Guid noteId);
    Task<Note> CreateNoteAsync(Note note);
    Task UpdateNoteAsync(Note note);
    Task DeleteNoteAsync(Guid noteId, Guid userId);

    // Query operations
    Task<IEnumerable<Note>> GetPinnedNotesAsync(Guid userId);
    Task<IEnumerable<Note>> GetCompletedNotesAsync(Guid userId);
    Task<IEnumerable<Note>> SearchNotesAsync(Guid userId, string searchTerm);
    Task<IEnumerable<Note>> GetNotesByTagAsync(Guid userId, string tag);
    Task<IEnumerable<Note>> GetOverdueNotesAsync(Guid userId);

    // Batch operations
    Task ArchiveNotesAsync(List<Guid> noteIds, Guid userId);
}
