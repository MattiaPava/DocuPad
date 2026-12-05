# SQLite Local Persistence with LINQ-like Query Builder

## Panoramica

Questa soluzione implementa una **persistenza locale SQLite** per DocuPad con un **query builder LINQ-like** nel modulo Shared che semplifica le ricerche e i filtri.

## Inizializzazione del Database

### Automatica (Consigliato)

Il database viene inizializzato automaticamente al startup dell'app:

```csharp
// In MauiProgram.cs
builder.Services.AddLocalDatabaseServices();  // Registra ILocalDbInitializer

// Il database viene creato automaticamente in:
// - Windows: %APPDATA%\DocuPad\Data\DocuPad.db3
// - Android: /data/data/com.companyname.docupad/files/DocuPad/Data/DocuPad.db3
// - iOS: Documents/DocuPad/Data/DocuPad.db3
```

### Manuale

Se vuoi inizializzare il database in un punto specifico:

```csharp
// In App.xaml.cs o durante l'inizializzazione dell'app
var dbInitializer = serviceProvider.GetRequiredService<ILocalDbInitializer>();
await dbInitializer.InitializeAsync();

// Verifica il percorso del database
var dbPath = dbInitializer.GetDatabasePath();
Console.WriteLine($"Database: {dbPath}");
```

## Query Builder LINQ-like

### Sintassi Base

Il query builder fornisce una sintassi fluent leggibile simile a LINQ:

```csharp
// Metodo 1: Da DbSet (consigliato)
var notebooks = await _dbContext.Notebooks
    .Query()
    .WhereEquals(n => n.IdEnte, userId)
    .OrderByDescending(n => n.CreatedAt)
    .Paginate(1, 10)
    .ToListAsync();

// Metodo 2: Da IQueryable
var query = _dbContext.Notebooks.Where(n => n.IdEnte == userId);
var results = await query
    .Query()
    .OrderByDescending(n => n.CreatedAt)
    .Take(5)
    .ToListAsync();
```

### Filtri Disponibili

#### WhereEquals - Uguaglianza
```csharp
// WHERE Name = "Blocconote di Lavoro"
var notebooks = await dbSet.Query()
    .WhereEquals(n => n.Name, "Blocconote di Lavoro")
    .ToListAsync();
```

#### WhereContains - Contiene (LIKE)
```csharp
// WHERE Title LIKE '%importante%'
var notes = await dbSet.Query()
    .WhereContains(n => n.Title, "importante")
    .ToListAsync();
```

#### WhereStartsWith - Inizia con
```csharp
// WHERE Name LIKE 'Blocco%'
var notebooks = await dbSet.Query()
    .WhereStartsWith(n => n.Name, "Blocco")
    .ToListAsync();
```

#### WhereEndsWith - Finisce con
```csharp
// WHERE Email LIKE '%@gmail.com'
var notes = await dbSet.Query()
    .WhereEndsWith(n => n.Email, "@gmail.com")
    .ToListAsync();
```

#### WhereBetween - Intervallo
```csharp
// WHERE Priority >= Low AND Priority <= High
var notes = await dbSet.Query()
    .WhereBetween(n => n.CreatedAt, startDate, endDate)
    .ToListAsync();
```

#### WhereGreaterThan / WhereLessThan
```csharp
// WHERE Priority > 2
var notes = await dbSet.Query()
    .WhereGreaterThan(n => n.Priority, 2)
    .ToListAsync();

// WHERE CreatedAt < DateTime.Now
var oldNotes = await dbSet.Query()
    .WhereLessThan(n => n.CreatedAt, DateTime.UtcNow)
    .ToListAsync();
```

#### WhereIn - In lista
```csharp
// WHERE Status IN ('Active', 'Archived')
var notes = await dbSet.Query()
    .WhereIn(n => n.Status, new[] { NoteStatus.Active, NoteStatus.Archived })
    .ToListAsync();
```

#### WhereNotIn - Non in lista
```csharp
// WHERE Status NOT IN ('Deleted')
var notes = await dbSet.Query()
    .WhereNotIn(n => n.Status, new[] { NoteStatus.Deleted })
    .ToListAsync();
```

#### WhereIsNull / WhereIsNotNull
```csharp
// WHERE DueDate IS NULL
var notes = await dbSet.Query()
    .WhereIsNull(n => n.DueDate)
    .ToListAsync();

// WHERE DueDate IS NOT NULL
var notesWithDue = await dbSet.Query()
    .WhereIsNotNull(n => n.DueDate)
    .ToListAsync();
```

#### Where - Predicato personalizzato
```csharp
// Filtro complesso personalizzato
var notes = await dbSet.Query()
    .Where(n => n.Priority > 2 && n.Title.Length > 5)
    .ToListAsync();
```

### Ordinamento

```csharp
// Ordina per CreatedAt ascendente
await dbSet.Query()
    .OrderByAscending(n => n.CreatedAt)
    .ToListAsync();

// Ordina per Priority discendente
await dbSet.Query()
    .OrderByDescending(n => n.Priority)
    .ToListAsync();

// Ordina multiplo (Priority desc, poi Name asc)
await dbSet.Query()
    .OrderByDescending(n => n.Priority)
    .ThenByAscending(n => n.Name)
    .ToListAsync();
```

### Paginazione

```csharp
// Pagina 1, 10 elementi per pagina
await dbSet.Query()
    .Paginate(1, 10)
    .ToListAsync();

// Skip e Take separati
await dbSet.Query()
    .Skip(20)
    .Take(10)
    .ToListAsync();

// Paginazione rapida (default 10 elementi)
await dbSet.Query()
    .PaginateDefault(1)
    .ToListAsync();

// Top N risultati
await dbSet.Query()
    .Top(5)
    .ToListAsync();
```

### Esecuzione Query

```csharp
// Lista completa
var all = await dbSet.Query().ToListAsync();

// Primo elemento o null
var first = await dbSet.Query().FirstOrDefaultAsync();

// Primo elemento (eccezione se non trovato)
var first = await dbSet.Query().FirstAsync();

// Elemento singolo (eccezione se zero o più di uno)
var single = await dbSet.Query().SingleAsync();

// Elemento singolo o null
var single = await dbSet.Query().SingleOrDefaultAsync();

// Conteggio
var count = await dbSet.Query()
    .WhereEquals(n => n.IdEnte, userId)
    .CountAsync();

// Verifica esistenza
var exists = await dbSet.Query()
    .WhereEquals(n => n.Name, "MyNote")
    .AnyAsync();
```

## Query Helpers - Scenari Comuni

### Ricerca Full-Text
```csharp
// Cerca in Name, Description, Content
var results = await dbSet
    .SearchByText(searchTerm, 
        n => n.Name, 
        n => n.Description, 
        n => n.Content)
    .ToListAsync();
```

### Filtri per Status/Enum
```csharp
// Filtro singolo status
var active = await dbSet.Query()
    .FilterByStatus(n => n.Status, NoteStatus.Active)
    .ToListAsync();

// Filtro multipli status (OR)
var multi = await dbSet.Query()
    .FilterByMultipleStatus(n => n.Status, 
        NoteStatus.Active, 
        NoteStatus.Draft)
    .ToListAsync();
```

### Filtri per Data
```csharp
// Intervallo date
var range = await dbSet.Query()
    .FilterByDateRange(n => n.CreatedAt, startDate, endDate)
    .ToListAsync();

// Note create negli ultimi 7 giorni
var recent = await dbSet.Query()
    .FilterByRecentCreation(n => n.CreatedAt, daysBack: 7)
    .ToListAsync();
```

### Filtri User/Tenant
```csharp
// Solo note dell'utente
var userNotes = await dbSet.Query()
    .FilterByUser(n => n.IdEnte, userId)
    .ToListAsync();
```

### Filtri Soft-Delete
```csharp
// Solo record attivi (non cancellati)
var active = await dbSet.Query()
    .FilterActive(n => n.IsDeleted)
    .ToListAsync();

// Solo record cancellati
var deleted = await dbSet.Query()
    .FilterDeleted(n => n.IsDeleted)
    .ToListAsync();
```

### Combinazione Comune (User + Status + Active)
```csharp
// Pattern comune: query per note attive di un utente con status specifico
var notes = await dbSet.Query()
    .FilterByUserStatusActive(
        n => n.IdEnte, userId,
        n => n.Status, NoteStatus.Active,
        n => n.IsDeleted)
    .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
    .Paginate(pageNumber, 20)
    .ToListAsync();
```

### Filtri per Priorità
```csharp
// Note con priorità alta o critica
var highPriority = await dbSet.Query()
    .FilterByThreshold(n => n.Priority, NotePriority.High)
    .ToListAsync();

// Note con priorità sotto media
var lowPriority = await dbSet.Query()
    .FilterByThresholdBelow(n => n.Priority, NotePriority.Medium)
    .ToListAsync();
```

### Statistiche Query
```csharp
// Conta risultati senza eseguire query completa
var stats = await dbSet.Query()
    .WhereEquals(n => n.IdEnte, userId)
    .GetStatsAsync();

Console.WriteLine($"Total: {stats.TotalCount}");
Console.WriteLine($"Has Results: {stats.HasResults}");
Console.WriteLine($"Is Empty: {stats.IsEmpty}");
```

## Esempi Completi

### Ricerca Note con Filtri Avanzati
```csharp
public async Task<List<NoteLocal>> SearchNotesAsync(
    Guid userId,
    string? searchTerm,
    NoteStatus? status,
    DateTime? dueDateFrom,
    DateTime? dueDateTo,
    int pageNumber = 1,
    int pageSize = 20)
{
    var query = _context.Notes.Query()
        .FilterByUser(n => n.IdEnte, userId)
        .FilterActive(n => n.IsDeleted);

    // Ricerca opzionale
    if (!string.IsNullOrEmpty(searchTerm))
    {
        query = query.SearchByText(searchTerm, 
            n => n.Title, 
            n => n.Content);
    }

    // Status opzionale
    if (status.HasValue)
    {
        query = query.FilterByStatus(n => n.Status, status.Value);
    }

    // Date range opzionale
    if (dueDateFrom.HasValue && dueDateTo.HasValue)
    {
        query = query.FilterByDateRange(
            n => n.DueDate, 
            dueDateFrom.Value, 
            dueDateTo.Value);
    }

    return await query
        .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
        .Paginate(pageNumber, pageSize)
        .ToListAsync();
}
```

### Dashboard - Statistiche Notebook
```csharp
public async Task<NotebookStatsDto> GetNotebookStatsAsync(Guid userId)
{
    var totalNotebooks = await _context.Notebooks.Query()
        .FilterByUser(n => n.IdEnte, userId)
        .FilterActive(n => n.IsDeleted)
        .CountAsync();

    var totalNotes = await _context.Notes.Query()
        .FilterByUser(n => n.IdEnte, userId)
        .FilterActive(n => n.IsDeleted)
        .CountAsync();

    var overdueNotes = await _context.Notes.Query()
        .FilterByUser(n => n.IdEnte, userId)
        .WhereLessThan(n => n.DueDate, DateTime.UtcNow)
        .WhereNotEquals(n => n.Status, NoteStatus.Completed)
        .CountAsync();

    var recentNotes = await _context.Notes.Query()
        .FilterByUser(n => n.IdEnte, userId)
        .FilterByRecentCreation(n => n.CreatedAt, daysBack: 7)
        .CountAsync();

    return new NotebookStatsDto
    {
        TotalNotebooks = totalNotebooks,
        TotalNotes = totalNotes,
        OverdueNotes = overdueNotes,
        RecentNotes = recentNotes
    };
}
```

## Percorsi Database su Diverse Piattaforme

### Windows
```
C:\Users\{username}\AppData\Roaming\DocuPad\Data\DocuPad.db3
```

### Android
```
/data/data/com.companyname.docupad/files/DocuPad/Data/DocuPad.db3
```

### iOS
```
~/Documents/DocuPad/Data/DocuPad.db3
```

### macOS
```
~/Library/Application Support/DocuPad/Data/DocuPad.db3
```

## Best Practices

1. **Sempre usare async/await**: Le query builder supportano solo operazioni async
2. **Filtering first, then ordering**: Filtra prima di ordinare per migliore performance
3. **Paginate large results**: Usa Paginate() per grandi set di dati
4. **Close DbContext properly**: Assicurati che il DbContext sia disposto correttamente
5. **Index often-queried properties**: IdEnte, IsDeleted, Status dovrebbero essere indexed
6. **Avoid N+1 queries**: Usa Include() per eager loading quando necessario

## Troubleshooting

### "Database locked" Error
- SQLite ha solo 1 writer alla volta
- Usa transazioni per operazioni batch
- Riduci durata transazioni

### "No results found"
- Verifica il percorso database: `dbInitializer.GetDatabasePath()`
- Controlla se database esiste: `dbInitializer.DatabaseExists()`
- Verifica dimensione: `dbInitializer.GetDatabaseFileSize()`

### Query Lenta
- Aggiungi paginazione con `Paginate()`
- Usa indici su proprietà filtrate frequentemente
- Riduci numero colonne con projections (`.Select()`)
