namespace Features.Notes.Repositories;

using Features.Notes.Models;
using Shared.Infrastructure.Data.Repositories;

/// <summary>
/// Repository interface for Note persistence operations
/// </summary>
public interface INoteRepository : IRepository<Note>
{
    /// <summary>
    /// Get all non-deleted notes in a notebook
    /// </summary>
    Task<IEnumerable<Note>> GetNotesByNotebookAsync(Guid notebookId);

    /// <summary>
    /// Get all pinned notes for a user
    /// </summary>
    Task<IEnumerable<Note>> GetPinnedNotesAsync(Guid userId);

    /// <summary>
    /// Get all completed notes for a user
    /// </summary>
    Task<IEnumerable<Note>> GetCompletedNotesAsync(Guid userId);

    /// <summary>
    /// Get overdue notes for a user
    /// </summary>
    Task<IEnumerable<Note>> GetOverdueNotesAsync(Guid userId);

    /// <summary>
    /// Search notes by title or content
    /// </summary>
    Task<IEnumerable<Note>> SearchNotesAsync(Guid userId, string searchTerm);

    /// <summary>
    /// Get notes by tag
    /// </summary>
    Task<IEnumerable<Note>> GetNotesByTagAsync(Guid userId, string tag);

    /// <summary>
    /// Get notes by category
    /// </summary>
    Task<IEnumerable<Note>> GetNotesByCategoryAsync(Guid userId, int category);

    /// <summary>
    /// Get note count by status
    /// </summary>
    Task<int> GetNoteCountAsync(Guid userId, int? status = null);

    /// <summary>
    /// Mark multiple notes as deleted
    /// </summary>
    Task ArchiveNotesAsync(List<Guid> noteIds, Guid userId);
}
