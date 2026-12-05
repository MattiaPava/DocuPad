namespace SharedUI.Services;

using SharedUI.Components;

/// <summary>
/// Utility class for managing Snackbar notifications
/// </summary>
public class SnackbarService
{
    private Snackbar? _snackbarInstance;

    /// <summary>
    /// Register the snackbar instance
    /// </summary>
    public void RegisterSnackbar(Snackbar snackbar)
    {
        _snackbarInstance = snackbar;
    }

    /// <summary>
    /// Show an info notification
    /// </summary>
    public async Task ShowInfo(string message, string? actionText = null)
    {
        await Show(message, SnackbarType.Info, actionText);
    }

    /// <summary>
    /// Show a success notification
    /// </summary>
    public async Task ShowSuccess(string message, string? actionText = null)
    {
        await Show(message, SnackbarType.Success, actionText);
    }

    /// <summary>
    /// Show a warning notification
    /// </summary>
    public async Task ShowWarning(string message, string? actionText = null)
    {
        await Show(message, SnackbarType.Warning, actionText);
    }

    /// <summary>
    /// Show an error notification
    /// </summary>
    public async Task ShowError(string message, string? actionText = null)
    {
        await Show(message, SnackbarType.Error, actionText);
    }

    /// <summary>
    /// Show a notification with custom type
    /// </summary>
    private async Task Show(string message, SnackbarType type, string? actionText = null)
    {
        if (_snackbarInstance != null)
        {
            _snackbarInstance.Message = message;
            _snackbarInstance.Type = type;
            _snackbarInstance.ActionText = actionText;
            await _snackbarInstance.Show();
        }
    }
}

