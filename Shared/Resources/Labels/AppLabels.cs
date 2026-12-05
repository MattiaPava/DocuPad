namespace Shared.Resources.Labels;

/// <summary>
/// Labels per l'interfaccia utente - condivise
/// </summary>
public static class SharedLabels
{
    // Common
    public const string Common_Add = "Aggiungi";
    public const string Common_Cancel = "Annulla";
    public const string Common_Delete = "Elimina";
    public const string Common_Edit = "Modifica";
    public const string Common_Loading = "Caricamento...";
    public const string Common_Save = "Salva";
    public const string Common_Search = "Cerca";
    public const string Common_Close = "Chiudi";
    public const string Common_Error = "Errore";
    public const string Common_Success = "Successo";
    public const string Common_Empty = "Vuoto";
}

/// <summary>
/// Labels specifiche per le Note
/// </summary>
public static class NotesLabels
{
    // Notebooks
    public const string Notebooks_Title = "Blocchi Note";
    public const string Notebooks_CreateNew = "Nuovo Blocco Note";
    public const string Notebooks_Empty = "Nessun blocco note. Crea il primo!";
    public const string Notebooks_NamePlaceholder = "Nome blocco note";
    public const string Notebooks_DescriptionPlaceholder = "Descrizione (opzionale)";

    // Notes
    public const string Notes_Title = "Note";
    public const string Notes_CreateNew = "Nuova Nota";
    public const string Notes_Empty = "Nessuna nota. Creane una!";
    public const string Notes_TitlePlaceholder = "Titolo nota";
    public const string Notes_ContentPlaceholder = "Contenuto nota";
    public const string Notes_Category = "Categoria";
    public const string Notes_Priority = "Priorità";
    public const string Notes_Status = "Stato";
    public const string Notes_DueDate = "Data Scadenza";
    public const string Notes_Tags = "Tag";
    public const string Notes_MarkAsComplete = "Segna come completata";
    public const string Notes_Pin = "Fissa in alto";
    public const string Notes_Unpin = "Rimuovi da in alto";
    public const string Notes_Duplicate = "Duplica";
    public const string Notes_Archive = "Archivia";
}

/// <summary>
/// Labels per le enumerazioni
/// </summary>
public static class EnumLabels
{
    // Categories
    public static string GetCategory(int value) => value switch
    {
        0 => "Generale",
        1 => "Lavoro",
        2 => "Personale",
        3 => "Importante",
        4 => "Urgente",
        5 => "Idee",
        6 => "Da Fare",
        7 => "Riunione",
        _ => "Generale"
    };

    // Priorities
    public static string GetPriority(int value) => value switch
    {
        0 => "Bassa",
        1 => "Media",
        2 => "Alta",
        3 => "Critica",
        _ => "Media"
    };

    // Status
    public static string GetStatus(int value) => value switch
    {
        0 => "Bozza",
        1 => "Pubblicata",
        2 => "Archiviata",
        3 => "Eliminata",
        _ => "Bozza"
    };
}
