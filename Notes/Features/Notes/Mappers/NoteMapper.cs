namespace Features.Notes.Mappers;

using Features.Notes.Models;
using Features.Notes.ViewModels;

/// <summary>
/// Mapper for converting between Note entities and ViewModels
/// </summary>
public class NoteMapper
{
    /// <summary>
    /// Map a Note entity to a NoteItemViewModel
    /// </summary>
    public NoteItemViewModel MapToItemViewModel(Note note)
    {
        return new NoteItemViewModel
        {
            Id = note.Id,
            Title = note.Title,
            Preview = note.Content.Length > 100 ? note.Content.Substring(0, 100) + "..." : note.Content,
            CreatedAt = note.CreatedAt,
            ModifiedAt = note.ModifiedAt,
            IsPinned = note.IsPinned,
            IsCompleted = note.IsCompleted,
            Priority = (int)note.Priority,
            BackgroundColor = note.BackgroundColor,
            NotebookId = note.NotebookId
        };
    }

    /// <summary>
    /// Map a Note entity to a NoteDetailViewModel
    /// </summary>
    public NoteDetailViewModel MapToDetailViewModel(Note note)
    {
        return new NoteDetailViewModel
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            NotebookId = note.NotebookId,
            Category = note.Category,
            Priority = note.Priority,
            Status = note.Status,
            Tags = note.Tags,
            DueDate = note.DueDate,
            IsPinned = note.IsPinned,
            IsCompleted = note.IsCompleted,
            BackgroundColor = note.BackgroundColor,
            IsMarkdown = note.IsMarkdown
        };
    }

    /// <summary>
    /// Map a NoteDetailViewModel to a Note entity
    /// </summary>
    public Note MapToEntity(NoteDetailViewModel viewModel)
    {
        return new Note
        {
            Id = viewModel.Id,
            Title = viewModel.Title,
            Content = viewModel.Content,
            NotebookId = viewModel.NotebookId,
            Category = viewModel.Category,
            Priority = viewModel.Priority,
            Status = viewModel.Status,
            Tags = viewModel.Tags,
            DueDate = viewModel.DueDate,
            IsPinned = viewModel.IsPinned,
            IsCompleted = viewModel.IsCompleted,
            BackgroundColor = viewModel.BackgroundColor,
            IsMarkdown = viewModel.IsMarkdown
        };
    }

    /// <summary>
    /// Map a Notebook entity to a NotebookViewModel
    /// </summary>
    public NotebookViewModel MapToViewModel(Notebook notebook)
    {
        return new NotebookViewModel
        {
            Id = notebook.Id,
            Name = notebook.Name,
            Description = notebook.Description,
            Color = notebook.Color,
            NoteCount = notebook.NoteCount,
            Notes = new System.Collections.ObjectModel.ObservableCollection<NoteItemViewModel>(
                notebook.Notes.Select(MapToItemViewModel).ToList()
            )
        };
    }

    /// <summary>
    /// Map a NotebookViewModel to a Notebook entity
    /// </summary>
    public Notebook MapToEntity(NotebookViewModel viewModel)
    {
        return new Notebook
        {
            Id = viewModel.Id,
            Name = viewModel.Name,
            Description = viewModel.Description,
            Color = viewModel.Color,
            NoteCount = viewModel.NoteCount
        };
    }
}
