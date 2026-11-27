# DocuPad - Build Instructions

## Descrizione Progetto

Progetto MAUI Blazor Hybrid con architettura modulare:
- **DocuPad**: App principale MAUI Blazor Hybrid
- **SharedUI**: Razor Class Library (.NET 9) con componenti UI riutilizzabili
- **Notes**: Libreria MAUI multipiattaforma
- **Shared**: Libreria MAUI multipiattaforma

## Come Compilare

### Opzione 1: Compilare solo l'app principale (CONSIGLIATO)

Usa il filtro della soluzione `DocuPad-Main.slnf` che include solo DocuPad e SharedUI:

```bash
dotnet build DocuPad-Main.slnf
```

Oppure specifica il framework target:

```bash
dotnet build DocuPad.csproj -f net9.0-windows10.0.19041.0
```

### Opzione 2: Compilare la soluzione completa

La compilazione della soluzione intera (`DocuPad.sln`) può fallire in IDE perché include progetti MAUI multipiattaforma che richiedono workload specifici per Android, iOS, ecc.

```bash
# Compilare solo DocuPad per Windows
dotnet build DocuPad.csproj -f net9.0-windows10.0.19041.0

# Compilare solo SharedUI
dotnet build ..\SharedUI\SharedUI.csproj
```

## Architettura

### SharedUI (Razor Class Library)

Responsabilità:
- Componenti Razor riutilizzabili (`SharedCard`, ecc.)
- Stili CSS scoped per i componenti
- Nessuna logica di dominio
- Nessuna dipendenza da MAUI

Struttura:
```
SharedUI/
??? SharedUI.csproj
??? _Imports.razor
??? Components/
    ??? SharedCard.razor
    ??? SharedCard.razor.css
```

### DocuPad (MAUI Blazor Hybrid)

Responsabilità:
- App principale multipiattaforma
- Pagine Blazor specifiche dell'app
- Logica di navigazione
- Integrazione di SharedUI

## Note Importanti

- **SharedUI** è compilato con SDK Razor per .NET 9 standard (non multipiattaforma MAUI)
- **DocuPad** usa BlazorWebView per integrare componenti Blazor in MAUI
- I componenti di SharedUI sono disponibili in DocuPad tramite `@using SharedUI.Components`

## Build Status

- ? **SharedUI**: Compila correttamente
- ? **DocuPad**: Compila per Windows .NET 9
- ? Integrazione componenti Razor funzionante

## Per aprire in Visual Studio

**IMPORTANTE**: Apri il file `DocuPad-Main.slnf` (non `DocuPad.sln`) per evitare errori di compilazione dovuti ai progetti MAUI multipiattaforma.

### Perché devo usare `.slnf`?

La soluzione `DocuPad.sln` contiene progetti MAUI multipiattaforma (Notes, Shared) che tentano di compilare SharedUI con multiple configurazioni di target framework (android, ios, maccatalyst, windows). Poiché ShareUI è una Razor Class Library standard `.NET 9`, questo causa un conflitto di configurazione.

Il file `DocuPad-Main.slnf` (Solution Filter) include solo:
- **DocuPad.csproj** (MAUI Blazor Hybrid)
- **SharedUI.csproj** (Razor Class Library .NET 9)

Questo evita il conflitto di configurazione e consente una compilazione pulita.

### Da Visual Studio
1. Apri `File` ? `Open` ? `Open File`
2. Seleziona `DocuPad-Main.slnf`
3. Build ? Build Solution

### Da Linea di Comando
```bash
# Con il filtro soluzione
dotnet build DocuPad-Main.slnf

# Oppure specifico il progetto principale
dotnet build DocuPad.csproj -f net9.0-windows10.0.19041.0
```

## Troubleshooting

**Errore: "CS0006: Metadata file 'SharedUI.dll' could not be found"**
- Assicurati di usare `DocuPad-Main.slnf` o di compilare dalla linea di comando
- Evita di aprire `DocuPad.sln` direttamente in Visual Studio

**Errore: "NETSDK1013: The TargetFramework value '' was not recognized"**
- Questo succede quando Visual Studio tenta di compilare la soluzione intera
- Usa `DocuPad-Main.slnf` per il filtro soluzione
