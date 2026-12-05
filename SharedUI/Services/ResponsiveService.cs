namespace SharedUI.Services;

using SharedUI.Components;

/// <summary>
/// Service for managing responsive design across mobile and desktop platforms
/// </summary>
public class ResponsiveService
{
    private int _currentWidth = 0;
    private Breakpoint _currentBreakpoint = Breakpoint.Mobile;

    public event Action<Breakpoint>? OnBreakpointChanged;

    /// <summary>
    /// Get the current viewport width
    /// </summary>
    public int CurrentWidth => _currentWidth;

    /// <summary>
    /// Get the current breakpoint
    /// </summary>
    public Breakpoint CurrentBreakpoint => _currentBreakpoint;

    /// <summary>
    /// Check if current breakpoint is mobile
    /// </summary>
    public bool IsMobile => _currentBreakpoint == Breakpoint.Mobile;

    /// <summary>
    /// Check if current breakpoint is tablet or larger
    /// </summary>
    public bool IsTabletOrLarger => _currentBreakpoint >= Breakpoint.Tablet;

    /// <summary>
    /// Check if current breakpoint is desktop or larger
    /// </summary>
    public bool IsDesktopOrLarger => _currentBreakpoint >= Breakpoint.Desktop;

    /// <summary>
    /// Set the viewport width and update breakpoint
    /// </summary>
    public void SetViewportWidth(int width)
    {
        _currentWidth = width;
        var newBreakpoint = CalculateBreakpoint(width);

        if (newBreakpoint != _currentBreakpoint)
        {
            _currentBreakpoint = newBreakpoint;
            OnBreakpointChanged?.Invoke(_currentBreakpoint);
        }
    }

    /// <summary>
    /// Calculate breakpoint based on width
    /// </summary>
    private Breakpoint CalculateBreakpoint(int width)
    {
        return width switch
        {
            < 768 => Breakpoint.Mobile,
            >= 768 and < 1024 => Breakpoint.Tablet,
            >= 1024 and < 1920 => Breakpoint.Desktop,
            _ => Breakpoint.DesktopLarge
        };
    }

    /// <summary>
    /// Get CSS class based on breakpoint
    /// </summary>
    public string GetBreakpointClass() => _currentBreakpoint switch
    {
        Breakpoint.Mobile => "bp-mobile",
        Breakpoint.Tablet => "bp-tablet",
        Breakpoint.Desktop => "bp-desktop",
        Breakpoint.DesktopLarge => "bp-desktop-lg",
        _ => "bp-mobile"
    };

    /// <summary>
    /// Get CSS grid template based on column count and breakpoint
    /// </summary>
    public string GetGridColumns(int mobileColumns = 1, int tabletColumns = 2, int desktopColumns = 3)
    {
        return _currentBreakpoint switch
        {
            Breakpoint.Mobile => $"repeat({mobileColumns}, 1fr)",
            Breakpoint.Tablet => $"repeat({tabletColumns}, 1fr)",
            Breakpoint.Desktop or Breakpoint.DesktopLarge => $"repeat({desktopColumns}, 1fr)",
            _ => $"repeat({mobileColumns}, 1fr)"
        };
    }
}
