namespace Features.Notes.Models;

using Shared.Core.Models;
using Shared.Core.Enums;

/// <summary>
/// Model representing a single note
/// </summary>
public class Note : SystemEntity
{
    /// <summary>
    /// Note title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Note content (body)
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Parent notebook identifier
    /// </summary>
    public Guid NotebookId { get; set; }

    /// <summary>
    /// Note category
    /// </summary>
    public NoteCategory Category { get; set; } = NoteCategory.General;

    /// <summary>
    /// Note priority level
    /// </summary>
    public NotePriority Priority { get; set; } = NotePriority.Medium;

    /// <summary>
    /// Current note status
    /// </summary>
    public NoteStatus Status { get; set; } = NoteStatus.Draft;

    /// <summary>
    /// Tags associated with the note
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Optional due date
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Whether note is pinned to top
    /// </summary>
    public bool IsPinned { get; set; } = false;

    /// <summary>
    /// Whether note is marked as completed (for todo-style notes)
    /// </summary>
    public bool IsCompleted { get; set; } = false;

    /// <summary>
    /// Custom background color (hex format)
    /// </summary>
    public string? BackgroundColor { get; set; }

    /// <summary>
    /// Whether content should be rendered as Markdown
    /// </summary>
    public bool IsMarkdown { get; set; } = false;

    /// <summary>
    /// Timestamp of last access
    /// </summary>
    public DateTime? LastAccessedAt { get; set; }

    /// <summary>
    /// Create a new note
    /// </summary>
    public Note() { }

    /// <summary>
    /// Create a new note with initial values
    /// </summary>
    public Note(Guid idEnte, Guid createdById, Guid notebookId, string title) 
        : base(idEnte, createdById)
    {
        NotebookId = notebookId;
        Title = title;
    }

    /// <summary>
    /// Mark note as completed
    /// </summary>
    public void MarkAsCompleted(Guid userId)
    {
        IsCompleted = true;
        UpdateModification(userId);
    }

    /// <summary>
    /// Toggle pin status
    /// </summary>
    public void TogglePin(Guid userId)
    {
        IsPinned = !IsPinned;
        UpdateModification(userId);
    }

    /// <summary>
    /// Update last access timestamp
    /// </summary>
    public void UpdateLastAccess()
    {
        LastAccessedAt = DateTime.UtcNow;
    }
}
