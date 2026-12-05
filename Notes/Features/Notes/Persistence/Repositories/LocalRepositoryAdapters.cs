namespace Features.Notes.Persistence.Repositories;

using Features.Notes.Models;
using Features.Notes.Models.Local;
using Features.Notes.Repositories;
using Shared.Core.Enums;

internal sealed class LocalNotebookRepositoryAdapter : INotebookRepository
{
    private readonly ILocalNotebookRepository _repository;

    public LocalNotebookRepositoryAdapter(ILocalNotebookRepository repository) => _repository = repository;

    public async Task<Notebook> AddAsync(Notebook entity)
    {
        var local = ToLocal(entity);
        await _repository.CreateAsync(local);
        return ToDomain(local);
    }

    public async Task UpdateAsync(Notebook entity)
    {
        await _repository.UpdateAsync(ToLocal(entity));
    }

    public async Task DeleteAsync(Notebook entity) => await _repository.DeleteAsync(entity.Id, entity.DeletedById ?? entity.CreatedById);

    public async Task<Notebook?> GetByIdAsync(Guid id)
    {
        var local = await _repository.GetByIdAsync(id);
        return local is null ? null : ToDomain(local);
    }

    public async Task<IEnumerable<Notebook>> GetAllAsync() => (await _repository.GetAllAsync(Guid.Empty)).Select(ToDomain);

    public Task SaveChangesAsync() => Task.CompletedTask;

    public async Task<IEnumerable<Notebook>> GetUserNotebooksAsync(Guid userId) =>
        (await _repository.GetOrderedAsync(userId)).Select(ToDomain);

    public async Task<Notebook?> GetDefaultNotebookAsync(Guid userId)
    {
        var local = await _repository.GetDefaultAsync(userId);
        return local is null ? null : ToDomain(local);
    }

    public async Task<bool> NotebookNameExistsAsync(Guid userId, string name, Guid? excludeId = null) =>
        (await _repository.SearchByNameAsync(userId, name)).Any(n => (!excludeId.HasValue || n.Id != excludeId.Value) &&
            string.Equals(n.Name, name, StringComparison.OrdinalIgnoreCase));

    public async Task<IEnumerable<Notebook>> GetOrderedNotebooksAsync(Guid userId) =>
        (await _repository.GetOrderedAsync(userId)).Select(ToDomain);

    private static NotebookLocal ToLocal(Notebook source) => new()
    {
        Id = source.Id,
        IdEnte = source.IdEnte,
        CreatedById = source.CreatedById,
        CreatedAt = source.CreatedAt,
        ModifiedById = source.ModifiedById,
        ModifiedAt = source.ModifiedAt,
        DeletedById = source.DeletedById,
        DeletedAt = source.DeletedAt,
        IsDeleted = source.IsDeleted,
        Version = source.Version,
        Name = source.Name,
        Description = source.Description,
        Color = source.Color,
        Icon = source.Icon,
        Order = source.Order,
        IsDefault = source.IsDefault,
        NoteCount = source.NoteCount
    };

    private static Notebook ToDomain(NotebookLocal source) => new()
    {
        Id = source.Id,
        IdEnte = source.IdEnte,
        CreatedById = source.CreatedById,
        CreatedAt = source.CreatedAt,
        ModifiedById = source.ModifiedById,
        ModifiedAt = source.ModifiedAt,
        DeletedById = source.DeletedById,
        DeletedAt = source.DeletedAt,
        IsDeleted = source.IsDeleted,
        Version = source.Version,
        Name = source.Name,
        Description = source.Description,
        Color = source.Color,
        Icon = source.Icon,
        Order = source.Order,
        IsDefault = source.IsDefault,
        NoteCount = source.NoteCount
    };
}

internal sealed class LocalNoteRepositoryAdapter : INoteRepository
{
    private readonly ILocalNoteRepository _repository;

    public LocalNoteRepositoryAdapter(ILocalNoteRepository repository) => _repository = repository;

    public async Task<Note> AddAsync(Note entity)
    {
        var local = ToLocal(entity);
        await _repository.CreateAsync(local);
        return ToDomain(local);
    }

    public async Task UpdateAsync(Note entity) => await _repository.UpdateAsync(ToLocal(entity));

    public async Task DeleteAsync(Note entity) => await _repository.DeleteAsync(entity.Id, entity.DeletedById ?? entity.CreatedById);

    public async Task<Note?> GetByIdAsync(Guid id)
    {
        var local = await _repository.GetByIdAsync(id);
        return local is null ? null : ToDomain(local);
    }

    public async Task<IEnumerable<Note>> GetAllAsync() => Enumerable.Empty<Note>();

    public Task SaveChangesAsync() => Task.CompletedTask;

    public async Task<IEnumerable<Note>> GetNotesByNotebookAsync(Guid notebookId) =>
        (await _repository.GetByNotebookAsync(notebookId)).Select(ToDomain);

    public async Task<IEnumerable<Note>> GetPinnedNotesAsync(Guid userId) =>
        (await _repository.GetPinnedAsync(userId)).Select(ToDomain);

    public async Task<IEnumerable<Note>> GetCompletedNotesAsync(Guid userId) =>
        (await _repository.GetByStatusAsync(userId, NoteStatus.Published)).Where(n => n.IsCompleted).Select(ToDomain);

    public async Task<IEnumerable<Note>> GetOverdueNotesAsync(Guid userId) =>
        (await _repository.GetOverdueAsync(userId)).Select(ToDomain);

    public async Task<IEnumerable<Note>> SearchNotesAsync(Guid userId, string searchTerm) =>
        (await _repository.SearchAsync(userId, searchTerm)).Select(ToDomain);

    public async Task<IEnumerable<Note>> GetNotesByTagAsync(Guid userId, string tag) =>
        (await _repository.GetByTagAsync(userId, tag)).Select(ToDomain);

    public async Task<IEnumerable<Note>> GetNotesByCategoryAsync(Guid userId, int category) =>
        (await _repository.GetByCategoryAsync(userId, (NoteCategory)category)).Select(ToDomain);

    public Task<int> GetNoteCountAsync(Guid userId, int? status = null) =>
        status.HasValue ? _repository.GetCountByStatusAsync(userId).ContinueWith(t => t.Result.GetValueOrDefault((NoteStatus)status.Value)) :
        _repository.CountAsync(userId);

    public async Task ArchiveNotesAsync(List<Guid> noteIds, Guid userId)
    {
        foreach (var id in noteIds)
            await _repository.DeleteAsync(id, userId);
    }

    private static NoteLocal ToLocal(Note source) => new()
    {
        Id = source.Id,
        IdEnte = source.IdEnte,
        CreatedById = source.CreatedById,
        CreatedAt = source.CreatedAt,
        ModifiedById = source.ModifiedById,
        ModifiedAt = source.ModifiedAt,
        DeletedById = source.DeletedById,
        DeletedAt = source.DeletedAt,
        IsDeleted = source.IsDeleted,
        Version = source.Version,
        Title = source.Title,
        Content = source.Content,
        NotebookId = source.NotebookId,
        Category = source.Category,
        Priority = source.Priority,
        Status = source.Status,
        Tags = source.Tags.ToList(),
        DueDate = source.DueDate,
        IsPinned = source.IsPinned,
        IsCompleted = source.IsCompleted,
        BackgroundColor = source.BackgroundColor,
        IsMarkdown = source.IsMarkdown
    };

    private static Note ToDomain(NoteLocal source) => new()
    {
        Id = source.Id,
        IdEnte = source.IdEnte,
        CreatedById = source.CreatedById,
        CreatedAt = source.CreatedAt,
        ModifiedById = source.ModifiedById,
        ModifiedAt = source.ModifiedAt,
        DeletedById = source.DeletedById,
        DeletedAt = source.DeletedAt,
        IsDeleted = source.IsDeleted,
        Version = source.Version,
        Title = source.Title,
        Content = source.Content,
        NotebookId = source.NotebookId,
        Category = source.Category,
        Priority = source.Priority,
        Status = source.Status,
        Tags = source.Tags.ToList(),
        DueDate = source.DueDate,
        IsPinned = source.IsPinned,
        IsCompleted = source.IsCompleted,
        BackgroundColor = source.BackgroundColor,
        IsMarkdown = source.IsMarkdown
    };
}
