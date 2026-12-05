# Local-First Hybrid Persistence Architecture

## Panoramica

Questa soluzione implementa un'architettura **local-first hybrid persistence** per il modulo Notes di DocuPad. L'obiettivo è fornire:

- ? **Persistenza locale immediata** con SQLite
- ? **Sincronizzazione verso cloud** (prossimamente)
- ? **Gestione dei conflitti** automatica
- ? **Strategie di retry** con exponential backoff
- ? **Soft-delete e audit trail** integrati

## Architettura

```
???????????????????????????????????????????????????????????
?                   MAUI Application Layer                ?
?              (Blazor Pages + Components)                ?
???????????????????????????????????????????????????????????
                     ?
???????????????????????????????????????????????????????????
?          Managers & Services (Business Logic)           ?
?         NoteManager, NoteService, SyncManager          ?
???????????????????????????????????????????????????????????
                     ?
???????????????????????????????????????????????????????????
?     Local Repositories (SQLite Persistence)             ?
?  ILocalNotebookRepository, ILocalNoteRepository         ?
???????????????????????????????????????????????????????????
                     ?
        ??????????????????????????????
        ?                            ?
   ????????????????          ??????????????????
   ?  LocalDb     ?          ?  SyncManager   ?
   ?  Context     ?          ?  (Hybrid)      ?
   ?  (EF Core)   ?          ?                ?
   ????????????????          ??????????????????
        ?                            ?
   ???????????????????????????????????????
   ?      Local SQLite Database            ?
   ?  ?? Notebooks (Local)                 ?
   ?  ?? Notes (Local)                     ?
   ?  ?? Sync Metadata (per entity)        ?
   ?????????????????????????????????????????
        ?
        ? (Prossimamente)
        ?
   ?????????????????????????????????????????
   ?      Remote Cloud Storage API         ?
   ?      (Implementazione successiva)     ?
   ?????????????????????????????????????????
```

## Modelli Dati

### SystemBaseLocal - Base Entity per Persistenza Locale

Classe base che estende tutti i modelli locali con metadata di sincronizzazione.

**Proprietà di Audit Trail:**
- `Id` - Identificatore unico
- `IdEnte` - Tenant/User identifier
- `CreatedBy/At`, `ModifiedBy/At`, `DeletedBy/At` - Audit trail completo
- `Version` - Versione per optimistic concurrency
- `IsDeleted` - Soft-delete flag

**Proprietà di Sync (Hybrid Persistence):**
- `SyncState` - Stato attuale: `Created`, `Modified`, `Synced`, `Deleted`, `Failed`, `Conflict`, `Syncing`
- `IsDirty` - Flag per indicare se ha cambiamenti locali non sincronizzati
- `LastSyncedAt` - Timestamp dell'ultimo sync riuscito
- `LastSyncFailedAt` - Timestamp dell'ultimo fallimento di sync
- `LastSyncError` - Messaggio di errore del fallimento precedente
- `SyncAttempts` - Numero di tentativi di sync (per retry strategy)
- `RemoteVersion` - Versione remota (per conflict detection)
- `RemoteModifiedAt` - Timestamp remoto (per conflict detection)
- `LocalChangeHash` - SHA256 del cambio locale
- `RemoteChangeHash` - SHA256 della versione remota
- `IsSyncing` - Flag per evitare sync concorrenti
- `SyncMetadata` - JSON custom per sync strategy selection

### NotebookLocal

```csharp
public class NotebookLocal : SystemBaseLocal
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public string? Color { get; set; } = "#2196F3";
    public string? Icon { get; set; }
    public int Order { get; set; }
    public bool IsDefault { get; set; }
    public int NoteCount { get; set; }
    public ICollection<NoteLocal> Notes { get; set; }
}
```

### NoteLocal

```csharp
public class NoteLocal : SystemBaseLocal
{
    public string Title { get; set; }
    public string Content { get; set; }
    public Guid NotebookId { get; set; }
    public NoteCategory Category { get; set; }
    public NotePriority Priority { get; set; }
    public NoteStatus Status { get; set; }
    public List<string> Tags { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsPinned { get; set; }
}
```

## Database SQLite

### Schema - LocalDbContext

**Tabella: Notebooks**
```sql
CREATE TABLE Notebooks (
    -- Primary Key
    Id TEXT PRIMARY KEY,

    -- Tenant
    IdEnte TEXT NOT NULL,

    -- Contenuto
    Name TEXT NOT NULL,
    Description TEXT,
    Color TEXT,
    Icon TEXT,
    Order INTEGER DEFAULT 0,
    IsDefault INTEGER DEFAULT 0,
    NoteCount INTEGER DEFAULT 0,

    -- Audit Trail
    CreatedById TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    ModifiedById TEXT,
    ModifiedAt TEXT,
    DeletedById TEXT,
    DeletedAt TEXT,
    IsDeleted INTEGER DEFAULT 0,
    Version INTEGER DEFAULT 1,

    -- Sync Metadata
    SyncState TEXT DEFAULT 'Created',
    LastSyncedAt TEXT,
    LastSyncFailedAt TEXT,
    LastSyncError TEXT,
    SyncAttempts INTEGER DEFAULT 0,
    RemoteVersion INTEGER,
    RemoteModifiedAt TEXT,
    LocalChangeHash TEXT,
    RemoteChangeHash TEXT,
    IsDirty INTEGER DEFAULT 1,
    IsSyncing INTEGER DEFAULT 0,
    SyncMetadata TEXT,

    -- Indexes
    INDEX idx_idEnte,
    INDEX idx_createdById,
    INDEX idx_isDeleted,
    INDEX idx_syncState,
    INDEX idx_isDirty
);
```

**Tabella: Notes**
- Similare a Notebooks con il foreign key `NotebookId`
- Proprietà aggiuntive: `Title`, `Content`, `Category`, `Priority`, `Status`, `Tags`, `DueDate`, `IsPinned`

## Repository Pattern

### ILocalRepository<T> - Generic Interface

Interfaccia generica che definisce tutte le operazioni disponibili:

**CRUD Operations:**
```csharp
Task<T?> GetByIdAsync(Guid id);
Task<IEnumerable<T>> GetAllAsync(Guid idEnte);
Task<IEnumerable<T>> GetAllIncludingDeletedAsync(Guid idEnte);
Task<T> CreateAsync(T entity);
Task<T> UpdateAsync(T entity);
Task<bool> DeleteAsync(Guid id, Guid deletedById);
Task<bool> HardDeleteAsync(Guid id);
```

**Sync Operations:**
```csharp
Task<IEnumerable<T>> GetPendingSyncAsync(Guid idEnte);
Task<IEnumerable<T>> GetFailedSyncAsync(Guid idEnte);
Task<IEnumerable<T>> GetConflictedAsync(Guid idEnte);
Task MarkAsSyncedAsync(Guid id, int remoteVersion, DateTime remoteModifiedAt);
Task MarkSyncFailedAsync(Guid id, string errorMessage);
Task MarkConflictAsync(Guid id, int remoteVersion, DateTime remoteModifiedAt);
```

**Query & Transaction Operations:**
```csharp
Task<int> CountAsync(Guid idEnte);
Task<bool> ExistsAsync(Guid id);
Task<IEnumerable<T>> SearchAsync(Guid idEnte, Func<T, bool> predicate);
Task<IAsyncDisposable> BeginTransactionAsync();
Task CommitTransactionAsync();
Task RollbackTransactionAsync();
```

### LocalRepositoryBase<T> - Abstract Base Implementation

Implementazione base in EF Core di tutte le operazioni.

### ILocalNotebookRepository & ILocalNoteRepository - Specific Interfaces

Interfacce specifiche con query custom:

**NotebookRepository:**
```csharp
Task<NotebookLocal?> GetDefaultAsync(Guid idEnte);
Task<IEnumerable<NotebookLocal>> GetAllWithNotesAsync(Guid idEnte);
Task<IEnumerable<NotebookLocal>> GetOrderedAsync(Guid idEnte);
Task<IEnumerable<NotebookLocal>> SearchByNameAsync(Guid idEnte, string searchTerm);
Task<IEnumerable<NotebookLocal>> GetWithUnsyncedNotesAsync(Guid idEnte);
```

**NoteRepository:**
```csharp
Task<IEnumerable<NoteLocal>> GetByNotebookAsync(Guid notebookId);
Task<IEnumerable<NoteLocal>> GetPinnedAsync(Guid idEnte);
Task<IEnumerable<NoteLocal>> GetByStatusAsync(Guid idEnte, NoteStatus status);
Task<IEnumerable<NoteLocal>> GetByPriorityAsync(Guid idEnte, NotePriority priority);
Task<IEnumerable<NoteLocal>> GetOverdueAsync(Guid idEnte);
Task<IEnumerable<NoteLocal>> GetDueWithinAsync(Guid idEnte, DateTime start, DateTime end);
Task<IEnumerable<NoteLocal>> GetByTagAsync(Guid idEnte, string tag);
Task<IEnumerable<NoteLocal>> GetByCategoryAsync(Guid idEnte, NoteCategory category);
Task<IEnumerable<NoteLocal>> SearchAsync(Guid idEnte, string searchTerm);
Task<IEnumerable<NoteLocal>> GetUnsyncedByNotebookAsync(Guid notebookId);
Task<IEnumerable<NoteLocal>> GetCreatedSinceAsync(Guid idEnte, DateTime since);
Task<IEnumerable<NoteLocal>> GetModifiedSinceAsync(Guid idEnte, DateTime since);
Task<Dictionary<NoteStatus, int>> GetCountByStatusAsync(Guid idEnte);
```

## Sync Manager

### ISyncManager - Orchestration Interface

Gestisce la sincronizzazione tra local SQLite e remote storage.

**Metodi Principali:**
```csharp
// Sync singoli entity
Task<SyncResult<NotebookLocal>> SyncNotebookAsync(Guid notebookId);
Task<SyncResult<NoteLocal>> SyncNoteAsync(Guid noteId);

// Sync batch
Task<IEnumerable<SyncResult<SystemBaseLocal>>> SyncAllPendingAsync(Guid idEnte);
Task<IEnumerable<SyncResult<NotebookLocal>>> SyncNotebooksWithUnsyncedNotesAsync(Guid idEnte);

// Conflict management
Task<IEnumerable<SystemBaseLocal>> GetFailedSyncEntitiesAsync(Guid idEnte);
Task<IEnumerable<SystemBaseLocal>> GetConflictedEntitiesAsync(Guid idEnte);
Task<SyncResult<SystemBaseLocal>> ResolveConflictAsync(Guid entityId, string strategy);
Task<IEnumerable<SyncResult<SystemBaseLocal>>> RetryFailedSyncAsync(Guid idEnte);

// Monitoring
Task<SyncStatistics> GetSyncStatisticsAsync(Guid idEnte);
Task ResetSyncStateAsync(Guid entityId);
```

### SyncResult<T> - Sync Operation Result

Contiene informazioni sul risultato di un'operazione di sync:

```csharp
public class SyncResult<T> where T : SystemBaseLocal
{
    public bool IsSuccess { get; set; }
    public T? Entity { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime SyncedAt { get; set; }
    public bool HasConflict { get; set; }
    public int? RemoteVersion { get; set; }
}
```

### SyncConfiguration - Configurazione

```csharp
public class SyncConfiguration
{
    public int MaxRetryAttempts { get; set; } = 5;
    public int InitialRetryDelayMs { get; set; } = 500;
    public double ExponentialBackoffMultiplier { get; set; } = 2.0;
    public bool BatchSync { get; set; } = true;
    public int BatchSize { get; set; } = 50;
    public bool AutoResolveConflicts { get; set; } = true;
    public string ConflictResolutionStrategy { get; set; } = "local-first";
}
```

### MockSyncManager - Testing Implementation

Implementazione mock che simula la sincronizzazione senza accesso al remote storage. Perfetta per sviluppo e testing prima dell'integrazione cloud.

**Funzionalità:**
- Simula delay di rete (100ms)
- Marchia entity come synced senza API remota
- Applica strategie di conflict resolution
- Gestisce retry e error tracking

## Flusso di Utilizzo

### 1. Creazione di una Nota

```csharp
// 1. UI crea nota in Blazor component
var newNote = new NoteLocal 
{
    Title = "Mia Nota",
    Content = "Contenuto",
    NotebookId = notebookId,
    IdEnte = currentUserId
};

// 2. Manager salva localmente (SQLite)
await _noteRepository.CreateAsync(newNote);
// ? SyncState="Created", IsDirty=true, CreatedAt=now

// 3. Background sync raccoglie entity con IsDirty=true
var pendingNotes = await _noteRepository.GetPendingSyncAsync(currentUserId);

// 4. SyncManager sincronizza verso cloud (prossimamente)
var result = await _syncManager.SyncNoteAsync(newNote.Id);
// ? RemoteVersion=1, LastSyncedAt=now, IsDirty=false
```

### 2. Modifica di una Nota

```csharp
// 1. UI modifica nota
note.MarkModified(currentUserId);
// ? Version++, ModifiedAt=now, IsDirty=true, SyncState="Modified"

// 2. Repository salva
await _noteRepository.UpdateAsync(note);

// 3. Background sync sincronizza automaticamente
```

### 3. Gestione dei Conflitti

```csharp
// Se remoto ha cambiamenti != da locale
// SyncManager rileva Version mismatch
var result = await _syncManager.SyncNoteAsync(noteId);
// ? result.HasConflict=true, result.SyncState="Conflict"

// Risolvi conflitto (local-first strategy)
var resolved = await _syncManager.ResolveConflictAsync(
    noteId, 
    strategy: "local-first" // local vince, remote scartato
);
```

### 4. Retry Falliti

```csharp
// Se sync fallisce (network error, etc)
await _syncManager.MarkSyncFailedAsync(
    noteId, 
    errorMessage: "Network timeout"
);
// ? SyncState="Failed", SyncAttempts++, LastSyncError set

// Retry con exponential backoff
var retried = await _syncManager.RetryFailedSyncAsync(currentUserId);
// Prova di nuovo con delay crescente
```

## Dependency Injection Setup

Nel `NotesServiceCollectionExtensions.cs`:

```csharp
// 1. Register LocalDbContext con SQLite
services.AddDbContext<LocalDbContext>(options =>
    options.UseSqlite("Data Source=...local.db")
);

// 2. Register Local Repositories
services.AddScoped<ILocalNotebookRepository, LocalNotebookRepository>();
services.AddScoped<ILocalNoteRepository, LocalNoteRepository>();

// 3. Register Sync Configuration
services.AddSingleton(new SyncConfiguration { ... });

// 4. Register SyncManager (attualmente MockSyncManager)
services.AddScoped<ISyncManager, MockSyncManager>();

// 5. Keep legacy mock repos for backward compatibility
services.AddScoped<INotebookRepository, MockNotebookRepository>();
services.AddScoped<INoteRepository, MockNoteRepository>();
```

## Migrazioni EF Core

Per creare/aggiornare il database:

```bash
# In progetto Notes
dotnet ef migrations add InitialLocalDb -c LocalDbContext
dotnet ef database update -c LocalDbContext
```

Le migrazioni vengono applicate automaticamente al primo run dell'app via EF Core.

## Prossimi Passi

### Fase 2: Implementazione Cloud Sync
- Creare `CloudSyncManager` che estende `SyncManagerBase`
- Integrazione API Azure/AWS per remote sync
- Implementare strategie di merge conflicts
- Gestire offline/online status

### Fase 3: Ottimizzazioni
- Lazy loading delle note per notebook grandi
- Compression di sync payload
- Incremental sync (solo delta changes)
- Push notification per remote changes

### Fase 4: Testing
- Unit tests per repository operations
- Integration tests per sync scenarios
- Load testing con molti entity
- Conflict resolution tests

## Best Practices

1. **Sempre usare async/await** - Non bloccare UI thread
2. **Gestire CancellationToken** - Consenti cancellazione operazioni lunghe
3. **Validare prima di sync** - Verifica integrità dati locali
4. **Logging completo** - Traccia tutte le operazioni di sync
5. **Soft-delete first** - Non cancellare mai localmente, usa soft-delete
6. **Version check** - Sempre controllare versione prima di update per concurrency
7. **Idempotent sync** - Sync ripetuto non deve duplicare dati

## Troubleshooting

### "Database is locked"
- SQLite ha 1 writer alla volta. Evita operazioni lunghe senza transaction.
- Usa `BeginTransactionAsync()` per batch operations.

### "Conflict detected"
- Local e remote hanno diverged. Visualizza UI per conflict resolution.
- Strategie: local-first (default), remote-first, manual merge.

### "Sync sempre fallisce"
- Controlla `LastSyncError` nel entity.
- Verifica network connectivity.
- Reset sync state: `await _syncManager.ResetSyncStateAsync(id)`.

### "Performance lenta con molte note"
- Aggiungi paginazione in queries.
- Usa indexed queries (SyncState, IsDirty, IdEnte).
- Lazy load collections: `.Include(n => n.Notes).Where(n => n.Id == id)`.

## File Structure

```
..\Notes\Features\Notes\
??? Models\
?   ??? Local\
?   ?   ??? SystemBaseLocal.cs          ? Base entity con sync metadata
?   ?   ??? NotebookLocal.cs            ? Notebook con sync
?   ?   ??? NoteLocal.cs                ? Note con sync
?   ??? Notebook.cs                     ? Entity remota (legacy)
?   ??? Note.cs                         ? Entity remota (legacy)
??? Persistence\
?   ??? LocalDb\
?   ?   ??? LocalDbContext.cs           ? EF Core DbContext
?   ?   ??? Migrations\                 ? EF Core migrations
?   ??? Repositories\
?   ?   ??? ILocalRepository.cs         ? Generic repository interface
?   ?   ??? LocalRepositoryBase.cs      ? Base implementation
?   ?   ??? ILocalNotebookRepository.cs ? Notebook-specific interface
?   ?   ??? LocalNotebookRepository.cs  ? Notebook implementation
?   ?   ??? ILocalNoteRepository.cs     ? Note-specific interface
?   ?   ??? LocalNoteRepository.cs      ? Note implementation
?   ??? Sync\
?       ??? SyncManager.cs              ? ISyncManager + abstractions
?       ??? SyncStateEnum.cs            ? Enum sync states
?       ??? MockSyncManager.cs          ? Testing implementation
??? Configuration\
    ??? NotesServiceCollectionExtensions.cs ? DI setup
```

## Referenze

- EF Core: https://docs.microsoft.com/ef/
- SQLite: https://www.sqlite.org/
- MAUI: https://learn.microsoft.com/maui/
- Soft Deletes Pattern: https://en.wikipedia.org/wiki/Soft_delete
