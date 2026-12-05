namespace Features.Notes.Models.Local;

using System.Collections.Generic;

/// <summary>
/// Local representation of a Notebook entity with hybrid persistence support.
/// Mirrors Features.Notes.Models.Notebook but includes sync metadata.
/// </summary>
public class NotebookLocal : SystemBaseLocal
{
    /// <summary>
    /// Notebook name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional notebook description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Custom notebook color (hex format, e.g., #2196F3)
    /// </summary>
    public string? Color { get; set; } = "#2196F3";

    /// <summary>
    /// Optional notebook icon (emoji or icon name)
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// Display order for sorting
    /// </summary>
    public int Order { get; set; } = 0;

    /// <summary>
    /// Whether this is the default notebook
    /// </summary>
    public bool IsDefault { get; set; } = false;

    /// <summary>
    /// Count of non-deleted notes in this notebook (cached, updated on note operations)
    /// </summary>
    public int NoteCount { get; set; } = 0;

    /// <summary>
    /// Collection of notes in this notebook (lazy loaded or populated as needed)
    /// </summary>
    public ICollection<NoteLocal> Notes { get; set; } = new List<NoteLocal>();

    // ========== DOMAIN METHODS ==========

    /// <summary>
    /// Adds a note to this notebook and updates the note count.
    /// </summary>
    public void AddNote(NoteLocal note)
    {
        if (note == null) throw new ArgumentNullException(nameof(note));
        if (note.NotebookId != this.Id) note.NotebookId = this.Id;

        Notes.Add(note);
        NoteCount++;
        MarkModified(this.ModifiedById ?? this.CreatedById);
    }

    /// <summary>
    /// Removes a note from this notebook and updates the note count.
    /// </summary>
    public void RemoveNote(NoteLocal note)
    {
        if (note == null) throw new ArgumentNullException(nameof(note));
        if (Notes.Remove(note))
        {
            NoteCount = Math.Max(0, NoteCount - 1);
            MarkModified(this.ModifiedById ?? this.CreatedById);
        }
    }

    /// <summary>
    /// Gets the count of active (non-deleted) notes.
    /// </summary>
    public int GetActiveNoteCount() => Notes.Count(n => !n.IsDeleted);

    /// <summary>
    /// Checks if this notebook has pending changes (itself or its notes).
    /// </summary>
    public bool HasPendingChanges() => IsDirty || Notes.Any(n => n.IsDirty);

    /// <summary>
    /// Gets all notes that need sync (modified, created, or deleted).
    /// </summary>
    public IEnumerable<NoteLocal> GetNotesNeedingSync() =>
        Notes.Where(n => n.IsDirty || n.SyncState != "Synced");
}
