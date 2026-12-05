# SharedUI Components Library

Una libreria completa di componenti UI riutilizzabili per applicazioni .NET MAUI e ASP.NET Core Blazor. Progettata per essere ibrida tra le piattaforme mobile (iOS, Android) e desktop (Windows, macOS).

## Struttura dei Componenti

### ?? Dialogs

Componenti per la visualizzazione di finestre di dialogo modali.

#### BaseDialog
Componente base per tutti i dialoghi.

```razor
<BaseDialog Title="Titolo"
            IsVisible="@isVisible"
            IsVisibleChanged="@((v) => isVisible = v)"
            PositiveButtonText="OK"
            NegativeButtonText="Cancel"
            OnPositiveButtonClicked="@OnConfirm"
            OnNegativeButtonClicked="@OnCancel"
            Size="DialogSize.Medium">
    <p>Contenuto del dialogo</p>
</BaseDialog>
```

**Parametri:**
- `Title`: Titolo del dialogo (string)
- `IsVisible`: Visibilità del dialogo (bool)
- `PositiveButtonText`: Testo bottone positivo (string)
- `NegativeButtonText`: Testo bottone negativo (string)
- `ShowCloseButton`: Mostra pulsante X (bool, default: true)
- `ShowActions`: Mostra pulsanti di azione (bool, default: true)
- `DismissibleOnBackdropClick`: Chiudi cliccando fuori (bool, default: true)
- `Size`: Dimensione del dialogo (DialogSize: Small, Medium, Large, FullScreen)

#### AlertDialog
Dialogo di notifica semplice.

```razor
<AlertDialog Title="Alert"
             Message="Questo è un messaggio"
             IsVisible="@isVisible"
             OkButtonText="Capito" />
```

#### ConfirmationDialog
Dialogo per conferme sì/no.

```razor
<ConfirmationDialog Title="Conferma"
                    Message="Sei sicuro?"
                    IsVisible="@isVisible"
                    OnConfirmed="@OnUserConfirmed"
                    OnCancelled="@OnUserCancelled" />
```

---

### ?? Buttons

Componenti per i pulsanti con varie varianti e stili.

#### BaseButton
Pulsante base con múltipli stili.

```razor
<BaseButton Text="Click me"
            Variant="ButtonVariant.Filled"
            Size="ButtonSize.Medium"
            Color="primary"
            OnClick="@HandleClick" />
```

**Parametri:**
- `Text`: Testo del pulsante (string)
- `Icon`: Icona del pulsante (string)
- `Variant`: Stile (ButtonVariant: Filled, Outlined, Text, Elevated)
- `Size`: Dimensione (ButtonSize: Small, Medium, Large)
- `Color`: Colore (string: "primary", "secondary", "success", "danger", "warning")
- `IsDisabled`: Disabilitato (bool)
- `IsLoading`: In caricamento (bool)
- `OnClick`: Callback al click (EventCallback)

**Colori disponibili:**
- `primary`: Blu (#007bff)
- `secondary`: Grigio (#6c757d)
- `success`: Verde (#28a745)
- `danger`: Rosso (#dc3545)
- `warning`: Giallo (#ffc107)

#### IconButton
Pulsante con solo icona, circolare.

```razor
<IconButton Icon="??"
            Tooltip="Home"
            OnClick="@HandleIconClick"
            Size="IconButtonSize.Medium" />
```

**Parametri:**
- `Icon`: Icona (string)
- `Tooltip`: Testo hover (string)
- `Size`: Dimensione (IconButtonSize: Small, Medium, Large)
- `OnClick`: Callback al click (EventCallback)

#### DropdownButton
Pulsante con menu a discesa.

```razor
@code {
    private List<DropdownItem> menuItems = new()
    {
        new DropdownItem { Label = "Opzione 1", Icon = "??" },
        new DropdownItem { Label = "Opzione 2", Icon = "??" },
        new DropdownItem { Label = "Elimina", Icon = "???", IsDisabled = false }
    };

    private void OnMenuItemSelected(DropdownItem item)
    {
        Console.WriteLine($"Selezionato: {item.Label}");
    }
}

<DropdownButton Text="Azioni"
                Icon="?"
                Items="@menuItems"
                OnItemSelected="@OnMenuItemSelected" />
```

---

### ?? AppBar

Componenti per la barra di navigazione, ottimizzati per diversi dispositivi.

#### AppBar (Desktop)
Barra di navigazione standard per desktop.

```razor
@code {
    private List<AppBarAction> actions = new()
    {
        new AppBarAction { Icon = "??", Tooltip = "Cerca" },
        new AppBarAction { Icon = "??", Tooltip = "Impostazioni" }
    };
}

<AppBar Title="Pagina"
        LeadingIcon="?"
        ShowLeadingIcon="true"
        TrailingActions="@actions"
        OnTrailingActionClicked="@OnActionClicked" />
```

#### SlideAppBar (Mobile)
Barra di navigazione mobile con drawer a scomparsa.

```razor
@code {
    private bool showDrawer = false;

    private void ToggleDrawer()
    {
        showDrawer = !showDrawer;
    }

    private async Task OnMenuToggled()
    {
        await InvokeAsync(() => ToggleDrawer());
    }
}

<SlideAppBar Title="Applicazione"
             ShowDrawer="@showDrawer"
             ShowDrawerChanged="@((v) => showDrawer = v)"
             OnMenuToggleClicked="@OnMenuToggled">
    <DrawerContent>
        <!-- Contenuto drawer -->
        <nav class="drawer-nav">
            <a href="/">Home</a>
            <a href="/settings">Impostazioni</a>
        </nav>
    </DrawerContent>
</SlideAppBar>
```

#### WindowsAppBar (Windows)
Barra di navigazione ottimizzata per Windows desktop.

```razor
<WindowsAppBar Title="Documento"
               LeadingIcon="??"
               ShowLeadingIcon="true"
               TrailingActions="@actions" />
```

---

### ?? Inputs

Componenti per gli input di dati.

#### TextInput
Input di testo singola riga.

```razor
<TextInput Label="Nome"
           @bind-Value="@userName"
           Placeholder="Inserisci il tuo nome"
           MaxLength="50"
           HelperText="Massimo 50 caratteri"
           LeadingIcon="??"
           ShowClear="true" />
```

**Parametri:**
- `Label`: Etichetta (string)
- `Placeholder`: Testo placeholder (string)
- `Value`: Valore (string, two-way binding)
- `InputType`: Tipo di input (string: "text", "email", "password", "number", "date")
- `LeadingIcon`: Icona iniziale (string)
- `TrailingIcon`: Icona finale (string)
- `MaxLength`: Lunghezza massima (int)
- `HasError`: Mostra errore (bool)
- `HelperText`: Testo d'aiuto (string)
- `IsDisabled`: Disabilitato (bool)
- `ShowClear`: Mostra bottone cancella (bool)

#### TextArea
Input di testo multi-riga.

```razor
<TextArea Label="Descrizione"
          @bind-Value="@description"
          Placeholder="Descrivi il tuo progetto"
          Rows="5"
          MaxLength="500"
          HelperText="Massimo 500 caratteri" />
```

**Parametri:**
- `Label`: Etichetta (string)
- `Placeholder`: Testo placeholder (string)
- `Value`: Valore (string, two-way binding)
- `Rows`: Numero di righe (int, default: 4)
- `MaxLength`: Lunghezza massima (int)
- `HasError`: Mostra errore (bool)
- `HelperText`: Testo d'aiuto (string)

#### EnumSelect
Dropdown per selezione di enum.

```razor
@code {
    public enum UserRole
    {
        [Display(Name = "Amministratore")]
        Admin,
        [Display(Name = "Utente")]
        User,
        [Display(Name = "Ospite")]
        Guest
    }

    private string selectedRole = string.Empty;
}

<EnumSelect Label="Ruolo"
            EnumType="typeof(UserRole)"
            @bind-Value="@selectedRole"
            AllowEmpty="true"
            EmptyOptionLabel="Seleziona un ruolo" />
```

---

### ?? Cards

Componenti per il contenimento e la visualizzazione di contenuti.

#### Card
Contenitore versatile per il contenuto.

```razor
<Card Title="Titolo Card"
      Variant="CardVariant.Elevated">
    <p>Contenuto della card</p>
    <FooterContent>
        <BaseButton Text="Azione" Color="primary" />
    </FooterContent>
</Card>
```

**Parametri:**
- `Title`: Titolo (string)
- `Variant`: Stile (CardVariant: Elevated, Outlined, Filled)
- `ChildContent`: Contenuto principale
- `HeaderContent`: Contenuto header
- `FooterContent`: Contenuto footer

#### Badge
Etichetta per classificare contenuti.

```razor
<Badge Text="Nuovo"
       Icon="?"
       Variant="BadgeVariant.Success"
       Size="BadgeSize.Medium" />
```

**Parametri:**
- `Text`: Testo del badge (string)
- `Icon`: Icona (string)
- `Variant`: Colore (BadgeVariant: Primary, Secondary, Success, Warning, Danger, Info)
- `Size`: Dimensione (BadgeSize: Small, Medium, Large)

#### Chip
Elemento compatto e interattivo.

```razor
<Chip Label="Tag 1"
      IsRemovable="true"
      OnRemoved="@OnChipRemoved"
      Variant="ChipVariant.Filled" />
```

**Parametri:**
- `Label`: Testo del chip (string)
- `LeadingIcon`: Icona iniziale (string)
- `TrailingIcon`: Icona finale (string)
- `IsSelected`: Selezionato (bool)
- `IsRemovable`: Rimovibile (bool)
- `Variant`: Stile (ChipVariant: Filled, Outlined)
- `OnClick`: Callback al click (EventCallback)
- `OnRemoved`: Callback alla rimozione (EventCallback)

---

## ?? Stili e Personalizzazione

Tutti i componenti supportano la personalizzazione attraverso classi CSS. I colori principali sono:

- **Primario**: #007bff (Blu)
- **Secondario**: #6c757d (Grigio)
- **Success**: #28a745 (Verde)
- **Danger**: #dc3545 (Rosso)
- **Warning**: #ffc107 (Giallo)

## ?? Layout e Responsività

Tutti i componenti sono ottimizzati per:
- **Mobile**: Schermi < 600px
- **Tablet**: Schermi 600px - 1024px
- **Desktop**: Schermi > 1024px

## ?? Utilizzo nelle Pagine

### Nella pagina Razor:
```razor
@page "/mypage"

<AppBar Title="Mi Pagina">
    <LeadingContent>...</LeadingContent>
</AppBar>

<div class="page-content">
    <Card Title="Contenuto">
        <TextInput Label="Nome" @bind-Value="@name" />
        <TextArea Label="Messaggio" @bind-Value="@message" />
        <BaseButton Text="Invia" Color="primary" OnClick="@Submit" />
    </Card>
</div>

@code {
    private string name = string.Empty;
    private string message = string.Empty;

    private void Submit()
    {
        // Logica
    }
}
```

## ?? Importazione

Tutti i componenti sono automaticamente importati tramite `_Imports.razor`:

```razor
@using SharedUI.Components
```

## ?? Checklist dei Componenti

- ? **Dialogs**: BaseDialog, AlertDialog, ConfirmationDialog
- ? **Buttons**: BaseButton, IconButton, DropdownButton
- ? **AppBars**: AppBar, SlideAppBar, WindowsAppBar
- ? **Inputs**: TextInput, TextArea, EnumSelect
- ? **Cards**: Card, Badge, Chip
- ? **Responsive Design**: Tutti i componenti
- ? **Cross-platform**: Mobile e Desktop

### ??? Progress Indicators

#### Progress
Indicatore di progresso lineare o circolare.

```razor
<!-- Linear Progress -->
<Progress Progress="@progressValue" 
          Label="Caricamento"
          ShowPercentage="true" />

<!-- Circular Progress -->
<Progress Progress="@progressValue" 
          ProgressType="ProgressType.Circular"
          ShowLabel="true" />
```

**Parametri:**
- `Progress`: Valore 0-100 (int)
- `Label`: Etichetta (string)
- `ShowPercentage`: Mostra percentuale (bool)
- `ShowLabel`: Mostra label interno (bool)
- `ProgressType`: Tipo (ProgressType: Linear, Circular)

#### Spinner
Indicatore di caricamento.

```razor
<Spinner IsVisible="@isLoading" 
         Message="Caricamento in corso..."
         SpinnerType="SpinnerType.Circle" />
```

**Parametri:**
- `IsVisible`: Visibilità (bool)
- `Message`: Messaggio (string)
- `SpinnerType`: Tipo (SpinnerType: Circle, Dots, Bars, Pulse)

#### Snackbar
Notifica temporanea.

```razor
<Snackbar @ref="snackbar"
          Message="Operazione completata"
          Type="SnackbarType.Success"
          ActionText="Annulla"
          Duration="3000" />

@code {
    private Snackbar snackbar;
    private SnackbarService snackbarService;

    protected override async Task OnInitializedAsync()
    {
        snackbarService.RegisterSnackbar(snackbar);
    }

    private async Task ShowNotification()
    {
        await snackbarService.ShowSuccess("Salvato!");
    }
}
```

---

### ?? Form Inputs

#### Switch
Interruttore on/off.

```razor
<Switch @bind-IsChecked="@isEnabled"
        Label="Abilita notifiche"
        HelperText="Ricevi aggiornamenti" />
```

#### Checkbox
Casella di controllo.

```razor
<Checkbox @bind-IsChecked="@agreeTerms"
          Label="Accetto i termini e le condizioni"
          IsIndeterminate="@isIndeterminate" />
```

#### RadioButton
Pulsante radio.

```razor
<RadioButton @bind-IsSelected="@isOption1"
             Label="Opzione 1"
             GroupName="optionGroup" />

<RadioButton @bind-IsSelected="@isOption2"
             Label="Opzione 2"
             GroupName="optionGroup" />
```

---

### ?? Layout

#### PageLayout
Layout responsive per pagine complete.

```razor
<PageLayout HeaderContent="@header"
            FooterContent="@footer"
            LayoutType="LayoutType.Default">
    <HeaderContent>
        <AppBar Title="Pagina" />
    </HeaderContent>

    <!-- Page Content -->
    <div class="page-content">
        <!-- Main content here -->
    </div>

    <FooterContent>
        <p>&copy; 2024 DocuPad</p>
    </FooterContent>
</PageLayout>
```

**LayoutType:**
- `Default`: Layout standard
- `Mobile`: Ottimizzato mobile
- `Desktop`: Ottimizzato desktop
- `TabletPortrait`: Tablet verticale
- `TabletLandscape`: Tablet orizzontale

---

## ?? Configurazione e Setup

### Per Blazor Web App

Nel `Program.cs`:
```csharp
using SharedUI.Extensions;

builder.Services.AddSharedUIComponents();
```

### Per MAUI Blazor

Nel `MauiProgram.cs`:
```csharp
using SharedUI.Extensions;

var builder = MauiApp.CreateBuilder()
    .UseMauiApp<App>()
    .Services.AddSharedUIComponents();
```

---

## ?? Riepilogo Componenti

| Categoria | Componenti |
|-----------|-----------|
| **Dialog** | BaseDialog, AlertDialog, ConfirmationDialog |
| **Button** | BaseButton, IconButton, DropdownButton |
| **AppBar** | AppBar, SlideAppBar, WindowsAppBar |
| **Input** | TextInput, TextArea, EnumSelect, Switch, Checkbox, RadioButton |
| **Card** | Card, Badge, Chip |
| **Progress** | Progress, Spinner, Snackbar |
| **Layout** | PageLayout |

**Totale Componenti: 20+**

---

## ?? Caratteristiche

? **Cross-Platform**: Mobile (iOS, Android) e Desktop (Windows, macOS)
? **Responsive Design**: Automatico per tutti i dispositivi
? **Accessibility**: ARIA labels e supporto tastiera
? **Customizable**: Varianti, colori e dimensioni
? **Performance**: Componenti leggeri e ottimizzati
? **Type-Safe**: Enumerazioni per varianti e stili
? **Well-Documented**: Esempi per ogni componente

---

## ?? Best Practices

1. **Importa sempre gli using:**
   ```csharp
   @using SharedUI.Components
   ```

2. **Usa le varianti appropriate:**
   - `ButtonVariant.Filled` per azioni primarie
   - `ButtonVariant.Outlined` per azioni secondarie
   - `ButtonVariant.Text` per link/azioni terziarie

3. **Gestisci gli errori nei form:**
   ```razor
   <TextInput HasError="@hasValidationError"
              HelperText="@errorMessage" />
   ```

4. **Responsive design:**
   - Usa `SlideAppBar` per mobile
   - Usa `AppBar` o `WindowsAppBar` per desktop
   - `PageLayout` gestisce automaticamente il responsive

---

## ?? Futuri Componenti da Aggiungere

- TabBar / Tabs
- BottomNavigation
- FAB (Floating Action Button)
- DatePicker / TimePicker
- Slider/Range Input
- List/ListView con virtualization
- Grid / GridView
- Carousel/Slider
- Autocomplete / SearchBox
- Rating Component
- Stepper/Wizard
- Tooltip / Popover

---

**Creato per DocuPad • SharedUI Component Library v1.0**

Libreria di componenti UI riutilizzabili per applicazioni .NET MAUI e ASP.NET Core Blazor
