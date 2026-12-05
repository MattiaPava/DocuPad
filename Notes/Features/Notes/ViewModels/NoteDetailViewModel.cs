namespace Features.Notes.ViewModels;

using Shared.Core.Enums;

/// <summary>
/// View model for detailed note editing
/// </summary>
public class NoteDetailViewModel : BaseViewModel
{
    private Guid _id;
    private string _title = string.Empty;
    private string _content = string.Empty;
    private string _preview = string.Empty;
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime? _modifiedAt;
    private Guid _notebookId;
    private NoteCategory _category;
    private NotePriority _priority;
    private NoteStatus _status;
    private List<string> _tags = new();
    private DateTime? _dueDate;
    private bool _isPinned;
    private bool _isCompleted;
    private string? _backgroundColor;
    private bool _isMarkdown;
    private bool _isLoading;
    private string? _errorMessage;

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

    public string Content
    {
        get => _content;
        set => SetProperty(ref _content, value);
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

    public Guid NotebookId
    {
        get => _notebookId;
        set => SetProperty(ref _notebookId, value);
    }

    public NoteCategory Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public NotePriority Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public NoteStatus Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public List<string> Tags
    {
        get => _tags;
        set => SetProperty(ref _tags, value);
    }

    public DateTime? DueDate
    {
        get => _dueDate;
        set => SetProperty(ref _dueDate, value);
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

    public string? BackgroundColor
    {
        get => _backgroundColor;
        set => SetProperty(ref _backgroundColor, value);
    }

    public bool IsMarkdown
    {
        get => _isMarkdown;
        set => SetProperty(ref _isMarkdown, value);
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

    public bool IsNewNote => Id == Guid.Empty;
}
