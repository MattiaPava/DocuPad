namespace Shared.Core.Enums;

/// <summary>
/// Note category enumeration
/// </summary>
public enum NoteCategory
{
    General = 0,
    Work = 1,
    Personal = 2,
    Important = 3,
    Urgent = 4,
    Ideas = 5,
    Todo = 6,
    Meeting = 7
}

/// <summary>
/// Note priority level
/// </summary>
public enum NotePriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

/// <summary>
/// Note status
/// </summary>
public enum NoteStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2,
    Deleted = 3
}
