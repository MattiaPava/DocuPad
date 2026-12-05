namespace Features.Notes.Models;

using Shared.Core.Models;

/// <summary>
/// Model representing a notebook (collection of notes)
/// </summary>
public class Notebook : SystemEntity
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
    /// Custom notebook color (hex format)
    /// </summary>
    public string? Color { get; set; } = "#2196F3";

    /// <summary>
    /// Optional notebook icon (emoji or icon name)
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int Order { get; set; } = 0;

    /// <summary>
    /// Whether this is the default notebook
    /// </summary>
    public bool IsDefault { get; set; } = false;

    /// <summary>
    /// Count of non-deleted notes in this notebook
    /// </summary>
    public int NoteCount { get; set; } = 0;

    /// <summary>
    /// Collection of notes in this notebook
    /// </summary>
    public ICollection<Note> Notes { get; set; } = new List<Note>();

    /// <summary>
    /// Create a new notebook
    /// </summary>
    public Notebook() { }

    /// <summary>
    /// Create a new notebook with initial values
    /// </summary>
    public Notebook(Guid idEnte, Guid createdById, string name) 
        : base(idEnte, createdById)
    {
        Name = name;
    }
}
