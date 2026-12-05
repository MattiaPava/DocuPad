namespace Features.Notes.Repositories;

using Features.Notes.Models;
using Shared.Infrastructure.Data.Repositories;

/// <summary>
/// Mock implementation of INotebookRepository for initial testing
/// </summary>
internal class MockNotebookRepository : INotebookRepository
{
    private readonly List<Notebook> _notebooks = new();

    public async Task<Notebook> AddAsync(Notebook entity)
    {
        _notebooks.Add(entity);
        return await Task.FromResult(entity);
    }

    public async Task UpdateAsync(Notebook entity)
    {
        var existing = _notebooks.FirstOrDefault(n => n.Id == entity.Id);
        if (existing != null)
        {
            _notebooks.Remove(existing);
            _notebooks.Add(entity);
        }
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Notebook entity)
    {
        _notebooks.Remove(entity);
        await Task.CompletedTask;
    }

    public async Task<Notebook?> GetByIdAsync(Guid id)
    {
        return await Task.FromResult(_notebooks.FirstOrDefault(n => n.Id == id));
    }

    public async Task<IEnumerable<Notebook>> GetAllAsync()
    {
        return await Task.FromResult(_notebooks.AsEnumerable());
    }

    public async Task SaveChangesAsync()
    {
        await Task.CompletedTask;
    }

    public async Task<IEnumerable<Notebook>> GetUserNotebooksAsync(Guid userId)
    {
        return await Task.FromResult(_notebooks
            .Where(n => n.IdEnte == userId && !n.IsDeleted)
            .OrderBy(n => n.Order)
            .ThenBy(n => n.Name));
    }

    public async Task<Notebook?> GetDefaultNotebookAsync(Guid userId)
    {
        return await Task.FromResult(_notebooks
            .FirstOrDefault(n => n.IdEnte == userId && n.IsDefault && !n.IsDeleted));
    }

    public async Task<bool> NotebookNameExistsAsync(Guid userId, string name, Guid? excludeId = null)
    {
        return await Task.FromResult(_notebooks
            .Where(n => n.IdEnte == userId && !n.IsDeleted)
            .Any(n => n.Name == name && (excludeId == null || n.Id != excludeId)));
    }

    public async Task<IEnumerable<Notebook>> GetOrderedNotebooksAsync(Guid userId)
    {
        return await Task.FromResult(_notebooks
            .Where(n => n.IdEnte == userId && !n.IsDeleted)
            .OrderBy(n => n.Order)
            .ThenBy(n => n.Name));
    }
}

/// <summary>
/// Mock implementation of INoteRepository for initial testing
/// </summary>
internal class MockNoteRepository : INoteRepository
{
    private readonly List<Note> _notes = new();

    public async Task<Note> AddAsync(Note entity)
    {
        _notes.Add(entity);
        return await Task.FromResult(entity);
    }

    public async Task UpdateAsync(Note entity)
    {
        var existing = _notes.FirstOrDefault(n => n.Id == entity.Id);
        if (existing != null)
        {
            _notes.Remove(existing);
            _notes.Add(entity);
        }
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Note entity)
    {
        _notes.Remove(entity);
        await Task.CompletedTask;
    }

    public async Task<Note?> GetByIdAsync(Guid id)
    {
        return await Task.FromResult(_notes.FirstOrDefault(n => n.Id == id));
    }

    public async Task<IEnumerable<Note>> GetAllAsync()
    {
        return await Task.FromResult(_notes.AsEnumerable());
    }

    public async Task SaveChangesAsync()
    {
        await Task.CompletedTask;
    }

    public async Task<IEnumerable<Note>> GetNotesByNotebookAsync(Guid notebookId)
    {
        return await Task.FromResult(_notes
            .Where(n => n.NotebookId == notebookId && !n.IsDeleted)
            .OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.ModifiedAt ?? n.CreatedAt));
    }

    public async Task<IEnumerable<Note>> GetPinnedNotesAsync(Guid userId)
    {
        return await Task.FromResult(_notes
            .Where(n => n.IdEnte == userId && n.IsPinned && !n.IsDeleted)
            .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt));
    }

    public async Task<IEnumerable<Note>> GetCompletedNotesAsync(Guid userId)
    {
        return await Task.FromResult(_notes
            .Where(n => n.IdEnte == userId && n.IsCompleted && !n.IsDeleted)
            .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt));
    }

    public async Task<IEnumerable<Note>> GetOverdueNotesAsync(Guid userId)
    {
        return await Task.FromResult(_notes
            .Where(n => n.IdEnte == userId && 
                   n.DueDate.HasValue && 
                   n.DueDate.Value < DateTime.UtcNow && 
                   !n.IsCompleted && 
                   !n.IsDeleted)
            .OrderBy(n => n.DueDate));
    }

    public async Task<IEnumerable<Note>> SearchNotesAsync(Guid userId, string searchTerm)
    {
        var term = searchTerm.ToLower();
        return await Task.FromResult(_notes
            .Where(n => n.IdEnte == userId && !n.IsDeleted &&
                   (n.Title.ToLower().Contains(term) || 
                    n.Content.ToLower().Contains(term)))
            .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt));
    }

    public async Task<IEnumerable<Note>> GetNotesByTagAsync(Guid userId, string tag)
    {
        return await Task.FromResult(_notes
            .Where(n => n.IdEnte == userId && !n.IsDeleted && n.Tags.Contains(tag))
            .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt));
    }

    public async Task<IEnumerable<Note>> GetNotesByCategoryAsync(Guid userId, int category)
    {
        return await Task.FromResult(_notes
            .Where(n => n.IdEnte == userId && !n.IsDeleted && (int)n.Category == category)
            .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt));
    }

    public async Task<int> GetNoteCountAsync(Guid userId, int? status = null)
    {
        var query = _notes.Where(n => n.IdEnte == userId && !n.IsDeleted);
        if (status.HasValue)
        {
            query = query.Where(n => (int)n.Status == status.Value);
        }
        return await Task.FromResult(query.Count());
    }

    public async Task ArchiveNotesAsync(List<Guid> noteIds, Guid userId)
    {
        foreach (var noteId in noteIds)
        {
            var note = _notes.FirstOrDefault(n => n.Id == noteId && n.IdEnte == userId);
            if (note != null)
            {
                note.MarkAsDeleted(userId);
            }
        }
        await Task.CompletedTask;
    }
}
