namespace Features.Notes.Models.Local;

using Shared.Core.Enums;

/// <summary>
/// Local representation of a Note entity with hybrid persistence support.
/// Mirrors Features.Notes.Models.Note but includes sync metadata.
/// </summary>
public class NoteLocal : SystemBaseLocal
{
    /// <summary>
    /// Note title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Note content (body/description)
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
    /// Tags associated with the note (comma-separated or JSON array)
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Optional due date for the note
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Whether note is pinned/starred
    /// </summary>
    public bool IsPinned { get; set; } = false;

    /// <summary>
    /// Whether the note is completed.
    /// </summary>
    public bool IsCompleted { get; set; } = false;

    public string? BackgroundColor { get; set; }

    public bool IsMarkdown { get; set; } = false;

    // ========== DOMAIN METHODS ==========

    /// <summary>
    /// Toggles the pinned state of this note.
    /// </summary>
    public void TogglePin(Guid modifiedById)
    {
        IsPinned = !IsPinned;
        MarkModified(modifiedById);
    }

    /// <summary>
    /// Updates note content and marks as modified.
    /// </summary>
    public void UpdateContent(string title, string content, Guid modifiedById)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty", nameof(title));
        if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Content cannot be empty", nameof(content));

        Title = title;
        Content = content;
        MarkModified(modifiedById);
    }

    /// <summary>
    /// Updates note metadata (category, priority, status, tags).
    /// </summary>
    public void UpdateMetadata(NoteCategory category, NotePriority priority, NoteStatus status, List<string>? tags, Guid modifiedById)
    {
        Category = category;
        Priority = priority;
        Status = status;
        if (tags != null) Tags = tags;
        MarkModified(modifiedById);
    }

    /// <summary>
    /// Sets due date for this note.
    /// </summary>
    public void SetDueDate(DateTime? dueDate, Guid modifiedById)
    {
        DueDate = dueDate;
        MarkModified(modifiedById);
    }

    /// <summary>
    /// Checks if note is overdue (past due date and not archived).
    /// </summary>
    public bool IsOverdue() => DueDate.HasValue && DueDate < DateTime.UtcNow && Status != NoteStatus.Archived;

    /// <summary>
    /// Gets note priority as displayable string.
    /// </summary>
    public string GetPriorityDisplay() => Priority switch
    {
        NotePriority.Low => "Bassa",
        NotePriority.Medium => "Media",
        NotePriority.High => "Alta",
        NotePriority.Critical => "Critica",
        _ => "Sconosciuta"
    };

    /// <summary>
    /// Gets note status as displayable string.
    /// </summary>
    public string GetStatusDisplay() => Status switch
    {
        NoteStatus.Draft => "Bozza",
        NoteStatus.Published => "Pubblicata",
        NoteStatus.Archived => "Archiviata",
        NoteStatus.Deleted => "Cancellata",
        _ => "Sconosciuto"
    };
}
