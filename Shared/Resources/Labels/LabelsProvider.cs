using System.Resources;
using Shared.Core.Enums;

namespace Shared.Resources.Labels;

/// <summary>
/// Provides access to localized labels from RESX files
/// </summary>
public static class LabelsProvider
{
    private static readonly ResourceManager SharedLabelsRM = new("Shared.Resources.Labels.SharedLabels", typeof(LabelsProvider).Assembly);
    private static readonly ResourceManager SharedEnumLabelsRM = new("Shared.Resources.Labels.SharedEnumLabels", typeof(LabelsProvider).Assembly);

    // ========== Common Labels ==========
    public static string Common_Add => GetSharedLabel("Common_Add") ?? "Aggiungi";
    public static string Common_Cancel => GetSharedLabel("Common_Cancel") ?? "Annulla";
    public static string Common_Delete => GetSharedLabel("Common_Delete") ?? "Elimina";
    public static string Common_Edit => GetSharedLabel("Common_Edit") ?? "Modifica";
    public static string Common_Loading => GetSharedLabel("Common_Loading") ?? "Caricamento...";
    public static string Common_Save => GetSharedLabel("Common_Save") ?? "Salva";
    public static string Common_Search => GetSharedLabel("Common_Search") ?? "Cerca";
    public static string Common_Close => GetSharedLabel("Common_Close") ?? "Chiudi";
    public static string Common_Error => GetSharedLabel("Common_Error") ?? "Errore";
    public static string Common_Success => GetSharedLabel("Common_Success") ?? "Successo";
    public static string Common_Empty => GetSharedLabel("Common_Empty") ?? "Vuoto";

    // ========== Notebooks Labels ==========
    public static string Notebooks_Title => GetSharedLabel("Notebooks_Title") ?? "Blocchi Note";
    public static string Notebooks_CreateNew => GetSharedLabel("Notebooks_CreateNew") ?? "Nuovo Blocco Note";
    public static string Notebooks_Empty => GetSharedLabel("Notebooks_Empty") ?? "Nessun blocco note. Crea il primo!";
    public static string Notebooks_NamePlaceholder => GetSharedLabel("Notebooks_NamePlaceholder") ?? "Nome blocco note";
    public static string Notebooks_DescriptionPlaceholder => GetSharedLabel("Notebooks_DescriptionPlaceholder") ?? "Descrizione (opzionale)";

    // ========== Notes Labels ==========
    public static string Notes_Title => GetSharedLabel("Notes_Title") ?? "Note";
    public static string Notes_CreateNew => GetSharedLabel("Notes_CreateNew") ?? "Nuova Nota";
    public static string Notes_Empty => GetSharedLabel("Notes_Empty") ?? "Nessuna nota. Creane una!";
    public static string Notes_TitlePlaceholder => GetSharedLabel("Notes_TitlePlaceholder") ?? "Titolo nota";
    public static string Notes_ContentPlaceholder => GetSharedLabel("Notes_ContentPlaceholder") ?? "Contenuto nota";
    public static string Notes_Category => GetSharedLabel("Notes_Category") ?? "Categoria";
    public static string Notes_Priority => GetSharedLabel("Notes_Priority") ?? "Priorità";
    public static string Notes_Status => GetSharedLabel("Notes_Status") ?? "Stato";
    public static string Notes_DueDate => GetSharedLabel("Notes_DueDate") ?? "Data Scadenza";
    public static string Notes_Tags => GetSharedLabel("Notes_Tags") ?? "Tag";
    public static string Notes_MarkAsComplete => GetSharedLabel("Notes_MarkAsComplete") ?? "Segna come completata";
    public static string Notes_Pin => GetSharedLabel("Notes_Pin") ?? "Fissa in alto";
    public static string Notes_Unpin => GetSharedLabel("Notes_Unpin") ?? "Rimuovi da in alto";
    public static string Notes_Duplicate => GetSharedLabel("Notes_Duplicate") ?? "Duplica";
    public static string Notes_Archive => GetSharedLabel("Notes_Archive") ?? "Archivia";

    // ========== Enum Labels - NoteCategory ==========
    public static string GetNoteCategoryLabel(NoteCategory category) =>
        GetSharedEnumLabel($"NoteCategory_{category}") ?? category.ToString();

    public static List<(NoteCategory Value, string Label)> GetNoteCategoryLabels() =>
        new()
        {
            (NoteCategory.General, GetNoteCategoryLabel(NoteCategory.General)),
            (NoteCategory.Work, GetNoteCategoryLabel(NoteCategory.Work)),
            (NoteCategory.Personal, GetNoteCategoryLabel(NoteCategory.Personal)),
            (NoteCategory.Important, GetNoteCategoryLabel(NoteCategory.Important)),
            (NoteCategory.Urgent, GetNoteCategoryLabel(NoteCategory.Urgent)),
            (NoteCategory.Ideas, GetNoteCategoryLabel(NoteCategory.Ideas)),
            (NoteCategory.Todo, GetNoteCategoryLabel(NoteCategory.Todo)),
            (NoteCategory.Meeting, GetNoteCategoryLabel(NoteCategory.Meeting)),
        };

    // ========== Enum Labels - NotePriority ==========
    public static string GetNotePriorityLabel(NotePriority priority) =>
        GetSharedEnumLabel($"NotePriority_{priority}") ?? priority.ToString();

    public static List<(NotePriority Value, string Label)> GetNotePriorityLabels() =>
        new()
        {
            (NotePriority.Low, GetNotePriorityLabel(NotePriority.Low)),
            (NotePriority.Medium, GetNotePriorityLabel(NotePriority.Medium)),
            (NotePriority.High, GetNotePriorityLabel(NotePriority.High)),
            (NotePriority.Critical, GetNotePriorityLabel(NotePriority.Critical)),
        };

    // ========== Enum Labels - NoteStatus ==========
    public static string GetNoteStatusLabel(NoteStatus status) =>
        GetSharedEnumLabel($"NoteStatus_{status}") ?? status.ToString();

    public static List<(NoteStatus Value, string Label)> GetNoteStatusLabels() =>
        new()
        {
            (NoteStatus.Draft, GetNoteStatusLabel(NoteStatus.Draft)),
            (NoteStatus.Published, GetNoteStatusLabel(NoteStatus.Published)),
            (NoteStatus.Archived, GetNoteStatusLabel(NoteStatus.Archived)),
            (NoteStatus.Deleted, GetNoteStatusLabel(NoteStatus.Deleted)),
        };

    // ========== Generic access ==========
    public static string Get(string key) => GetSharedLabel(key) ?? key;

    public static string Get(string key, params object[] args) => string.Format(Get(key), args);

    public static string GetEnumLabel(Enum value) =>
        GetSharedEnumLabel($"{value.GetType().Name}_{value}") ?? value.ToString();

    // ========== Private Helper Methods ==========
    private static string? GetSharedLabel(string key) =>
        SharedLabelsRM.GetString(key);

    private static string? GetSharedEnumLabel(string key) =>
        SharedEnumLabelsRM.GetString(key);
}
