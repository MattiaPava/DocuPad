# DocuPad

DocuPad è un'applicazione multipiattaforma sviluppata con .NET MAUI progettata per creare, organizzare e gestire note in modo semplice ed efficace, consentendo successivamente l'esportazione dei contenuti in formati documentali come Markdown e PDF.

## Obiettivi del progetto

L'obiettivo di DocuPad è fornire uno strumento leggero e moderno per:

- Creare e modificare note strutturate
- Organizzare informazioni e appunti personali
- Gestire contenuti in formato Markdown
- Generare documentazione esportabile in PDF
- Separare l'interfaccia utente dalla logica di business tramite un'architettura modulare

## Architettura

La soluzione è organizzata in più progetti:

### DocuPad

Applicazione principale .NET MAUI che contiene l'interfaccia utente e coordina le funzionalità dell'applicazione.

### DocuPad.Note

Modulo dedicato alla gestione delle note, incluse creazione, modifica, salvataggio e organizzazione dei contenuti.

### DocuPad.Print

Modulo responsabile della generazione e dell'esportazione dei documenti nei formati supportati.

### DocuPad.Core

Libreria condivisa contenente modelli, servizi e logica di business riutilizzabile dai vari moduli dell'applicazione.

## Tecnologie utilizzate

- .NET MAUI
- C#
- MVVM
- Markdown
- PDF Generation
- Dependency Injection

## Stato del progetto

🚧 Progetto in fase di sviluppo.

Le funzionalità e l'architettura sono attualmente in evoluzione e potranno subire modifiche durante lo sviluppo.

## Mockup


## Roadmap

- [ ] Gestione note
- [ ] Editor Markdown
- [ ] Esportazione PDF
- [ ] Organizzazione per categorie
- [ ] Ricerca note
- [ ] Backup e sincronizzazione

## Autore

**Mattia Pavanello**

Sviluppatore software con esperienza nell'automazione industriale e interesse crescente verso architetture software, sistemi distribuiti e Industrial IoT.
