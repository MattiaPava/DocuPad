namespace Features.Notes.ViewModels;

using System.Collections.ObjectModel;

/// <summary>
/// View model for managing notebooks
/// </summary>
public class NotebooksListViewModel : BaseViewModel
{
    private ObservableCollection<NotebookViewModel> _notebooks = new();
    private NotebookViewModel? _selectedNotebook;
    private bool _isLoading;
    private string? _errorMessage;

    public ObservableCollection<NotebookViewModel> Notebooks
    {
        get => _notebooks;
        set => SetProperty(ref _notebooks, value);
    }

    public NotebookViewModel? SelectedNotebook
    {
        get => _selectedNotebook;
        set => SetProperty(ref _selectedNotebook, value);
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
}
