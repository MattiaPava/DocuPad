namespace SharedUI.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Dialog size enumeration
/// </summary>
public enum DialogSize
{
    Small,
    Medium,
    Large,
    FullScreen
}

/// <summary>
/// Button variant enumeration
/// </summary>
public enum ButtonVariant
{
    Filled,
    Outlined,
    Text,
    Elevated
}

/// <summary>
/// Button size enumeration
/// </summary>
public enum ButtonSize
{
    Small,
    Medium,
    Large
}

/// <summary>
/// Icon button size enumeration
/// </summary>
public enum IconButtonSize
{
    Small,
    Medium,
    Large
}

/// <summary>
/// Dropdown position enumeration
/// </summary>
public enum DropdownPosition
{
    Bottom,
    Top,
    Left,
    Right
}

/// <summary>
/// Dropdown item class
/// </summary>
public class DropdownItem
{
    public string Label { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string? Value { get; set; }
    public bool IsDisabled { get; set; }
}

/// <summary>
/// App bar action class
/// </summary>
public class AppBarAction
{
    public string Icon { get; set; } = string.Empty;
    public string? Tooltip { get; set; }
    public bool IsDisabled { get; set; }
    public string? Value { get; set; }
}

/// <summary>
/// Badge variant enumeration
/// </summary>
public enum BadgeVariant
{
    Primary,
    Secondary,
    Success,
    Warning,
    Danger,
    Info
}

/// <summary>
/// Badge size enumeration
/// </summary>
public enum BadgeSize
{
    Small,
    Medium,
    Large
}

/// <summary>
/// Card variant enumeration
/// </summary>
public enum CardVariant
{
    Elevated,
    Outlined,
    Filled
}

/// <summary>
/// Chip variant enumeration
/// </summary>
public enum ChipVariant
{
    Filled,
    Outlined
}

/// <summary>
/// Progress type enumeration
/// </summary>
public enum ProgressType
{
    Linear,
    Circular
}

/// <summary>
/// Spinner type enumeration
/// </summary>
public enum SpinnerType
{
    Circle,
    Dots,
    Bars,
    Pulse
}

/// <summary>
/// Snackbar type enumeration
/// </summary>
public enum SnackbarType
{
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// Input type enumeration
/// </summary>
public enum InputType
{
    Text,
    Email,
    Password,
    Number,
    Tel,
    Url,
    Date,
    Time,
    DateTime,
    Search
}

/// <summary>
/// Text input validation result
/// </summary>
public class ValidationResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// List item class for list components
/// </summary>
public class ListItem
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public object? Value { get; set; }
    public bool IsSelected { get; set; }
    public bool IsDisabled { get; set; }
}

/// <summary>
/// Grid column definition
/// </summary>
public class GridColumn
{
    public string Header { get; set; } = string.Empty;
    public string? PropertyName { get; set; }
    public string Width { get; set; } = "auto";
    public bool IsSortable { get; set; }
    public RenderFragment? CellTemplate { get; set; }
}

/// <summary>
/// Tab item class
/// </summary>
public class TabItem
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public RenderFragment? Content { get; set; }
    public bool IsDisabled { get; set; }
}

/// <summary>
/// Stepper step class
/// </summary>
public class StepperStep
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Description { get; set; }
    public StepStatus Status { get; set; } = StepStatus.Pending;
    public bool IsEditable { get; set; }
    public bool IsDisabled { get; set; }
}

/// <summary>
/// Step status enumeration
/// </summary>
public enum StepStatus
{
    Pending,
    Active,
    Completed,
    Error
}

/// <summary>
/// Toast position enumeration
/// </summary>
public enum ToastPosition
{
    TopStart,
    TopCenter,
    TopEnd,
    MiddleStart,
    MiddleCenter,
    MiddleEnd,
    BottomStart,
    BottomCenter,
    BottomEnd
}

/// <summary>
/// Responsive breakpoint enumeration
/// </summary>
public enum Breakpoint
{
    Mobile,      // < 768px
    Tablet,      // 768px - 1024px
    Desktop,     // 1024px - 1920px
    DesktopLarge // > 1920px
}

/// <summary>
/// Alignment enumeration
/// </summary>
public enum Alignment
{
    Start,
    Center,
    End,
    Stretch
}

/// <summary>
/// Direction enumeration
/// </summary>
public enum Direction
{
    Row,
    Column,
    RowReverse,
    ColumnReverse
}

/// <summary>
/// Enum item class for EnumSelect
/// </summary>
public class EnumItem
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

/// <summary>
/// Layout type enumeration
/// </summary>
public enum LayoutType
{
    Default,
    Mobile,
    Desktop,
    TabletPortrait,
    TabletLandscape
}
