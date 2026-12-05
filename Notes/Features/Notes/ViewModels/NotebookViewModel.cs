namespace Features.Notes.ViewModels;

using System.Collections.ObjectModel;

/// <summary>
/// View model for a single notebook
/// </summary>
public class NotebookViewModel : BaseViewModel
{
    private Guid _id;
    private string _name = string.Empty;
    private string? _description;
    private string? _color;
    private int _noteCount;
    private bool _isSelected;
    private ObservableCollection<NoteItemViewModel> _notes = new();

    public Guid Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string? Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string? Color
    {
        get => _color;
        set => SetProperty(ref _color, value);
    }

    public int NoteCount
    {
        get => _noteCount;
        set => SetProperty(ref _noteCount, value);
    }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public ObservableCollection<NoteItemViewModel> Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }
}
