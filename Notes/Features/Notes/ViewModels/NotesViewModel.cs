namespace Features.Notes.ViewModels;

using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Shared.Core.Enums;
using Shared.Resources.Labels;

/// <summary>
/// Main view model for notes management
/// </summary>
public class NotesViewModel : BaseViewModel
{
    private NotebooksListViewModel _notebooksVM = new();
    private ObservableCollection<NoteItemViewModel> _currentNotes = new();
    private NoteDetailViewModel? _selectedNoteVM;
    private bool _isLoading;
    private string? _errorMessage;

    public NotebooksListViewModel NotebooksVM
    {
        get => _notebooksVM;
        set => SetProperty(ref _notebooksVM, value);
    }

    public ObservableCollection<NoteItemViewModel> CurrentNotes
    {
        get => _currentNotes;
        set => SetProperty(ref _currentNotes, value);
    }

    public NoteDetailViewModel? SelectedNoteVM
    {
        get => _selectedNoteVM;
        set => SetProperty(ref _selectedNoteVM, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    // Data sources for pickers - loaded from RESX labels
    public List<string> CategoriesSource { get; } = LabelsProvider.GetNoteCategoryLabels()
        .Select(x => x.Label)
        .ToList();

    public List<string> PrioritiesSource { get; } = LabelsProvider.GetNotePriorityLabels()
        .Select(x => x.Label)
        .ToList();

    public List<string> StatusesSource { get; } = LabelsProvider.GetNoteStatusLabels()
        .Select(x => x.Label)
        .ToList();

    // Commands
    public ICommand CreateNoteCommand { get; }
    public ICommand SelectNoteCommand { get; }
    public ICommand SelectNotebookCommand { get; }
    public ICommand SaveNoteCommand { get; }
    public ICommand DeleteNoteCommand { get; }
    public ICommand TogglePinCommand { get; }
    public ICommand ToggleCompleteCommand { get; }
    public ICommand DuplicateNoteCommand { get; }
    public ICommand ArchiveNoteCommand { get; }

    public NotesViewModel()
    {
        CreateNoteCommand = new Command(CreateNote);
        SelectNoteCommand = new Command<NoteItemViewModel>(SelectNote);
        SelectNotebookCommand = new Command<NotebookViewModel>(SelectNotebook);
        SaveNoteCommand = new Command(SaveNote);
        DeleteNoteCommand = new Command(DeleteNote);
        TogglePinCommand = new Command(TogglePin);
        ToggleCompleteCommand = new Command(ToggleComplete);
        DuplicateNoteCommand = new Command(DuplicateNote);
        ArchiveNoteCommand = new Command(ArchiveNote);
    }

    private void CreateNote()
    {
        var newNote = new NoteDetailViewModel
        {
            Id = Guid.NewGuid(),
            NotebookId = NotebooksVM.SelectedNotebook?.Id ?? Guid.Empty,
            Category = NoteCategory.General,
            Priority = NotePriority.Medium,
            Status = NoteStatus.Draft
        };
        SelectedNoteVM = newNote;
    }

    private void SelectNote(NoteItemViewModel noteItem)
    {
        if (noteItem == null) return;

        var selectedNote = new NoteDetailViewModel
        {
            Id = noteItem.Id,
            Title = noteItem.Title,
            Preview = noteItem.Preview,
            CreatedAt = noteItem.CreatedAt,
            ModifiedAt = noteItem.ModifiedAt,
            IsPinned = noteItem.IsPinned,
            IsCompleted = noteItem.IsCompleted,
            NotebookId = noteItem.NotebookId
        };
        SelectedNoteVM = selectedNote;
    }

    private void SelectNotebook(NotebookViewModel notebook)
    {
        if (notebook == null) return;

        NotebooksVM.SelectedNotebook = notebook;
        // Load notes for selected notebook
        LoadNotesForNotebook(notebook.Id);
    }

    private void SaveNote()
    {
        if (SelectedNoteVM == null) return;

        SelectedNoteVM.IsLoading = true;
        try
        {
            // TODO: Call service to save note
            SelectedNoteVM.IsLoading = false;
            ErrorMessage = null;
        }
        catch (Exception ex)
        {
            SelectedNoteVM.ErrorMessage = $"Errore: {ex.Message}";
            SelectedNoteVM.IsLoading = false;
        }
    }

    private void DeleteNote()
    {
        if (SelectedNoteVM == null) return;

        // TODO: Call service to delete note
        CurrentNotes.Remove(CurrentNotes.FirstOrDefault(n => n.Id == SelectedNoteVM.Id));
        SelectedNoteVM = null;
    }

    private void TogglePin()
    {
        if (SelectedNoteVM == null) return;

        SelectedNoteVM.IsPinned = !SelectedNoteVM.IsPinned;
        SaveNote();
    }

    private void ToggleComplete()
    {
        if (SelectedNoteVM == null) return;

        SelectedNoteVM.IsCompleted = !SelectedNoteVM.IsCompleted;
        SaveNote();
    }

    private void DuplicateNote()
    {
        if (SelectedNoteVM == null) return;

        var duplicatedNote = new NoteDetailViewModel
        {
            Id = Guid.NewGuid(),
            Title = $"{SelectedNoteVM.Title} (Copia)",
            Content = SelectedNoteVM.Content,
            Category = SelectedNoteVM.Category,
            Priority = SelectedNoteVM.Priority,
            Status = NoteStatus.Draft,
            Tags = new List<string>(SelectedNoteVM.Tags),
            NotebookId = SelectedNoteVM.NotebookId
        };
        SelectedNoteVM = duplicatedNote;
    }

    private void ArchiveNote()
    {
        if (SelectedNoteVM == null) return;

        SelectedNoteVM.Status = NoteStatus.Archived;
        SaveNote();
    }

    private void LoadNotesForNotebook(Guid notebookId)
    {
        IsLoading = true;
        try
        {
            // TODO: Load notes from service
            IsLoading = false;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Errore: {ex.Message}";
            IsLoading = false;
        }
    }
}

