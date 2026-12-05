namespace Features.Notes.ViewModels;

/// <summary>
/// View model for displaying note items in lists
/// </summary>
public class NoteItemViewModel : BaseViewModel
{
    private Guid _id;
    private string _title = string.Empty;
    private string _preview = string.Empty;
    private DateTime _createdAt;
    private DateTime? _modifiedAt;
    private bool _isPinned;
    private bool _isCompleted;
    private int _priority;
    private string? _backgroundColor;
    private Guid _notebookId;

    public Guid Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Preview
    {
        get => _preview;
        set => SetProperty(ref _preview, value);
    }

    public DateTime CreatedAt
    {
        get => _createdAt;
        set => SetProperty(ref _createdAt, value);
    }

    public DateTime? ModifiedAt
    {
        get => _modifiedAt;
        set => SetProperty(ref _modifiedAt, value);
    }

    public bool IsPinned
    {
        get => _isPinned;
        set => SetProperty(ref _isPinned, value);
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set => SetProperty(ref _isCompleted, value);
    }

    public int Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public string? BackgroundColor
    {
        get => _backgroundColor;
        set => SetProperty(ref _backgroundColor, value);
    }

    public Guid NotebookId
    {
        get => _notebookId;
        set => SetProperty(ref _notebookId, value);
    }
}
