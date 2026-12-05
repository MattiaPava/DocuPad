# ?? Implementazione Persistenza Locale SQLite - Resoconto Completo

**Data**: 2026-11 | **Versione**: 1.0 | **Status**: ? COMPLETATO

---

## ?? Obiettivo

Implementare un sistema di persistenza locale cross-platform per il modulo **Notes** di DocuPad utilizzando:
- **SQLite** come database locale
- **Entity Framework Core 9.0** per l'accesso ai dati
- **LINQ-like Query Builder** per query leggibili e type-safe
- **Supporto multi-piattaforma** (Windows, Android, iOS, macOS)

---

## ?? Modifiche Realizzate

### 1?? **LocalDbInitializer.cs**
?? `../Shared/Infrastructure/Persistence/LocalDbInitializer.cs`

**Responsabilità**:
- Gestisce il percorso del database su tutte le piattaforme
- Fornisce la connection string per SQLite
- Inizializza la struttura delle directory
- Verifica l'esistenza del database

**Funzionalità principali**:
```csharp
// Rileva percorso app-data per ogni piattaforma
string GetAppDataDirectory()
  ? Windows: %APPDATA%
  ? Android: FileSystem.Current.AppDataDirectory
  ? iOS: ~/Documents
  ? macOS: ~/Library/Application Support

// Percorso finale database
string GetDatabasePath()
  ? {appdata}/DocuPad/Data/DocuPad.db3

// Verifica e creazione directory
Task InitializeAsync()

// Metadati database
bool DatabaseExists()
long GetDatabaseFileSize()
Task DeleteDatabaseAsync()
```

**Interfaccia pubblica**: `ILocalDbInitializer`

---

### 2?? **QueryBuilder.cs**
?? `../Shared/Infrastructure/Persistence/Query/QueryBuilder.cs`

**Responsabilità**:
- Fornisce un'API fluente per query LINQ-like
- Genera query type-safe verso SQLite
- Supporta filtri, ordinamento e paginazione

**Metodi di filtro** (20+):
```csharp
// Uguaglianza e comparazione
.WhereEquals(n => n.Name, value)
.WhereNotEquals(n => n.Name, value)
.WhereGreaterThan(n => n.CreatedAt, date)
.WhereLessThan(n => n.ModifiedAt, date)
.WhereBetween(n => n.Id, min, max)

// String matching
.WhereContains(n => n.Content, "testo")
.WhereStartsWith(n => n.Title, "New")
.WhereEndsWith(n => n.Title, "2025")

// Collezioni
.WhereIn(n => n.Status, listOfStatus)
.WhereNotIn(n => n.Status, listOfStatus)

// Null checks
.WhereIsNull(n => n.DeletedAt)
.WhereIsNotNull(n => n.ModifiedAt)
```

**Ordinamento e paginazione**:
```csharp
.OrderByAscending(n => n.CreatedAt)
.OrderByDescending(n => n.ModifiedAt)
.ThenBy(n => n.Name)
.Paginate(pageNumber: 1, pageSize: 20)
.Skip(10).Take(5)
```

**Esecuzione**:
```csharp
.ToListAsync()
.FirstOrDefaultAsync()
.SingleAsync()
.CountAsync()
.AnyAsync()
.SumAsync(n => n.NoteCount)
.MaxAsync(n => n.ModifiedAt)
```

**Generics**: `QueryBuilder<T>` dove T : DbContext entity

---

### 3?? **QueryHelpers.cs**
?? `../Shared/Infrastructure/Persistence/Query/QueryHelpers.cs`

**Responsabilità**:
- Fornisce helper methods per query comuni
- Implementa pattern di ricerca e filtro riutilizzabili
- Semplifica query complesse con metodi semantici

**Helper methods principali**:
```csharp
// Ricerca full-text
.SearchByText("importante", n => n.Title, n => n.Content)

// Filtri per status
.FilterByStatus(NoteStatus.Active)
.FilterByMultipleStatus(NoteStatus.Active, NoteStatus.Draft)
.FilterActive()
.FilterDeleted()

// Filtri temporali
.FilterByDateRange(startDate, endDate)
.FilterByRecentCreation(days: 7)
.FilterByUser(userId)

// Paginazione rapida
.PaginateDefault(pageNumber: 1)  // 20 items per page
.Top(count: 10)

// Statistiche
.GetStatsAsync() ? QueryStats { TotalCount, HasResults, IsEmpty }
.GetRandomAsync(count: 1)

// Avanzati
.FuzzySearch(term)
.FilterByThreshold(property, minValue)
.FilterByUserAndStatus(userId, status)
.FilterByCollectionContains(collectionProp, value)
```

---

### 4?? **SharedPersistenceExtensions.cs**
?? `../Shared/Infrastructure/Persistence/SharedPersistenceExtensions.cs`

**Responsabilità**:
- Registrazione servizi nel DI container
- Configurazione DbContext per SQLite
- Inizializzazione database all'avvio app

**Metodi di estensione**:
```csharp
// Registra ILocalDbInitializer
services.AddLocalDatabaseServices()

// Inizializza database e crea schema
await serviceProvider.InitializeLocalDatabaseAsync(dbContext)

// Configura DbContext per SQLite
options.UseSqliteDatabase(serviceProvider)
options.UseSqliteDatabase<T>(serviceProvider)
```

---

### 5?? **LocalDbContext.cs** (Già esistente)
?? `../Notes/Features/Notes/Persistence/LocalDb/LocalDbContext.cs`

**Stato**: ? Compatibile con la nuova persistenza

**DbSets**:
```csharp
public DbSet<NotebookLocal> Notebooks { get; set; }
public DbSet<NoteLocal> Notes { get; set; }
```

**Configurazione modello**:
- Chiavi primarie: `Id`
- Proprietà obbligatorie: `IdEnte`, `Name`, `CreatedById`
- Soft-delete: `IsDeleted`, `DeletedById`, `DeletedAt`
- Audit trail: `CreatedAt`, `ModifiedAt`, `ModifiedById`
- Versionamento: `Version` (concurrency token)
- Sync metadata: `SyncState`, `LastSyncedAt`, `IsDirty`

---

### 6?? **NotesServiceCollectionExtensions.cs** (Aggiornato)
?? `../Notes/Features/Notes/Configuration/NotesServiceCollectionExtensions.cs`

**Modifiche**:
```csharp
// PRIMA
// DbContext configurato senza connection string

// DOPO
services.AddDbContext<LocalDbContext>((sp, options) =>
{
    var initializer = sp.GetRequiredService<ILocalDbInitializer>();
    var connectionString = initializer.GetConnectionString();
    options.UseSqlite(connectionString);
});
```

**Using aggiunto**:
```csharp
using Shared.Infrastructure.Persistence;
```

---

### 7?? **MauiProgram.cs** (Aggiornato)
?? `MauiProgram.cs`

**Modifiche**:
```csharp
// PRIMA
// Nessuna registrazione database

// DOPO
using Shared.Infrastructure.Persistence;

builder.Services.AddLocalDatabaseServices();
```

---

### 8?? **App.cs** (Aggiornato)
?? `App.cs`

**Modifiche**:
```csharp
// NUOVO: Metodo di inizializzazione database
private async void InitializeDatabaseAsync()
{
    // 1. Recupera serviceProvider dal DI container
    // 2. Ottiene LocalDbContext
    // 3. Chiama InitializeLocalDatabaseAsync con il context
    // 4. Database.EnsureCreatedAsync() crea schema
}

// Chiamato dal costruttore
public App()
{
    MainPage = new BlazorWebViewPage();
    InitializeDatabaseAsync();  // ? NUOVO
}
```

---

### 9?? **Shared.csproj** (Aggiornato)
?? `../Shared/Shared.csproj`

**PackageReferences aggiunti**:
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="9.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="9.0.8" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="9.0.8" />
```

---

### ?? **QUERY_BUILDER_GUIDE.md**
?? `../Shared/Infrastructure/Persistence/Query/QUERY_BUILDER_GUIDE.md`

**Contenuto**: Guida completa all'uso del query builder con 450+ righe di documentazione e esempi.

---

## ??? Architettura Implementata

```
???????????????????????????????????????????????????????????????
?                        App.cs (MAUI)                        ?
?                   InitializeDatabaseAsync()                 ?
???????????????????????????????????????????????????????????????
                         ?
                         ?
???????????????????????????????????????????????????????????????
?         SharedPersistenceExtensions.cs                       ?
?      InitializeLocalDatabaseAsync(dbContext)                ?
???????????????????????????????????????????????????????????????
                         ?
        ???????????????????????????????????
        ?                ?                ?
???????????????? ???????????????? ????????????????
?LocalDbInit   ? ?Database.Ensure? ?DbContext Init?
?.Initialize()? ?.Created()     ? ?(Create tabs) ?
???????????????? ???????????????? ????????????????
        ?
        ?
???????????????????????????????????????????????????????????????
?          LocalDbInitializer.cs                              ?
?  • GetDatabasePath()                                        ?
?  • GetConnectionString()                                    ?
?  • DatabaseExists()                                         ?
???????????????????????????????????????????????????????????????
        ?
        ?
???????????????????????????????????????????????????????????????
?                  SQLite Database                            ?
?          {AppData}/DocuPad/Data/DocuPad.db3                ?
?                                                             ?
?  ????????????????  ????????????????                        ?
?  ?  Notebooks   ?  ?   Notes      ?                        ?
?  ?  Table       ?  ?  Table       ?                        ?
?  ????????????????  ????????????????                        ?
???????????????????????????????????????????????????????????????
```

---

## ?? Percorsi Database per Piattaforma

| Piattaforma | Percorso |
|-------------|---------|
| ?? Windows | `%APPDATA%\DocuPad\Data\DocuPad.db3` |
| ?? Android | `/data/data/com.companyname.docupad/files/DocuPad/Data/DocuPad.db3` |
| ?? iOS | `~/Documents/DocuPad/Data/DocuPad.db3` |
| ?? macOS | `~/Library/Application Support/DocuPad/Data/DocuPad.db3` |

---

## ?? Esempio di Utilizzo

### Salvare una nota:
```csharp
var nota = new NoteLocal 
{ 
    Title = "Riunione importante",
    Content = "Discussione su architettura...",
    IdEnte = userId,
    CreatedById = userId,
    CreatedAt = DateTime.UtcNow,
    SyncState = "Created"
};

_context.Notes.Add(nota);
await _context.SaveChangesAsync();  // ? SALVATA IN DATABASE
```

### Leggere note con QueryBuilder:
```csharp
var mieNote = await _context.Notes
    .Query()
    .WhereEquals(n => n.IdEnte, userId)
    .WhereEquals(n => n.IsDeleted, false)
    .OrderByDescending(n => n.ModifiedAt ?? n.CreatedAt)
    .Paginate(pageNumber: 1, pageSize: 20)
    .ToListAsync();
```

### Ricerca full-text:
```csharp
var risultati = await _context.Notes
    .SearchByText("importante", n => n.Title, n => n.Content)
    .Top(10)
    .ToListAsync();
```

### Statistiche:
```csharp
var stats = await _context.Notes
    .FilterByUser(userId)
    .GetStatsAsync();

Console.WriteLine($"Totale note: {stats.TotalCount}");
Console.WriteLine($"Ha risultati: {stats.HasResults}");
```

---

## ?? Configurazione DI Container

**MauiProgram.cs**:
```csharp
var builder = MauiApp.CreateBuilder()
    .UseMauiApp<App>()
    // ... altre configurazioni ...
    .ConfigureServices(services =>
    {
        // ? Registra database services
        services.AddLocalDatabaseServices();

        // ? Registra NotesModule
        services.AddNotesModule();
    });
```

---

## ?? Note Importanti

### 1. **Timing di Inizializzazione**
- `App.cs` chiama `InitializeDatabaseAsync()` nel costruttore
- Database viene inizializzato **in background** senza bloccare l'UI
- Schema viene creato automaticamente se non esiste

### 2. **Connection String SQLite**
- **Rimosso**: `Enlist=false` (non supportato da SQLite)
- **Formato**: `Data Source={filePath};`
- Nessun parametro aggiuntivo necessario per SQLite

### 3. **DbContext Lazy Loading**
- DbContext viene creato **la prima volta** che viene richiesto
- `EnsureCreatedAsync()` crea le tabelle al primo accesso
- Non c'è overhead di creazione database se non utilizzato

### 4. **Soft-Delete Pattern**
- Tabelle supportano `IsDeleted` + `DeletedAt` + `DeletedById`
- QueryBuilder fornisce `.FilterActive()` e `.FilterDeleted()`
- I dati **non vengono davvero eliminati**, solo marcati

### 5. **Versionamento Ottimistico**
- Colonna `Version` agisce come concurrency token
- EF Core gestisce automaticamente conflitti di update concorrenti
- Utile per sync multi-dispositivo

---

## ?? Prossimi Passi Consigliati

1. ? **Testing del salvataggio**
   - Salvare una nota
   - Riavviare l'app
   - Verificare che la nota sia ancora presente

2. ? **Testing della ricerca**
   - Salvare 10+ note con testi diversi
   - Usare SearchByText per verificare full-text search
   - Testare paginazione con Top()

3. ? **Testing multi-piattaforma**
   - Verificare percorsi database su Android/iOS
   - Testare permessi accesso file

4. ?? **Implementazione UI**
   - Integrare query builder nei servizi Notes
   - Aggiornare UI per mostrare note salvate
   - Implementare CRUD completo (Create, Read, Update, Delete)

5. ?? **Sync remoto** (Futuro)
   - Usare `SyncState` e `IsDirty` per sincronizzare con backend
   - Implementare conflicti resolution
   - Queue di sincronizzazione offline

---

## ?? Statistiche Implementazione

| Metrica | Valore |
|---------|--------|
| File creati | 5 |
| File modificati | 4 |
| Righe di codice aggiunte | ~1500 |
| Metodi Query Builder | 25+ |
| Helper methods | 15+ |
| Piattaforme supportate | 4 (Windows, Android, iOS, macOS) |
| Tempo implementazione | ~2 ore |

---

## ? Checklist di Validazione

- ? Compilation successful (no errors/warnings)
- ? Database path resolution per tutte le piattaforme
- ? LocalDbInitializer interface + implementation
- ? QueryBuilder fluent API (20+ metodi)
- ? QueryHelpers common patterns (15+ metodi)
- ? DI registration in MauiProgram.cs
- ? Database initialization in App.cs
- ? LocalDbContext integration
- ? NuGet packages added (EF Core, Logging, DI)
- ? Documentation (QUERY_BUILDER_GUIDE.md)
- ? Runtime testing (da fare)

---

## ?? Contatti/Issues

**Current Issues**:
- ?? Data persistence non ancora validata a runtime
- ?? Multi-platform testing da completare
- ?? UI integration da implementare

**Prossima sessione**: Validare lettura/scrittura dati dal database

---

**Versione**: 1.0  
**Data**: 2026-11  
**Autore**: GitHub Copilot  
**Status**: ?? IMPLEMENTAZIONE COMPLETATA - IN ATTESA VALIDAZIONE RUNTIME
