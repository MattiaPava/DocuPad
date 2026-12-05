namespace SharedUI.Services;

using SharedUI.Components;

/// <summary>
/// Dialog configuration options
/// </summary>
public class DialogOptions
{
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public string PositiveButtonText { get; set; } = "Ok";
    public string? NegativeButtonText { get; set; }
    public string? NeutralButtonText { get; set; }
    public DialogSize Size { get; set; } = DialogSize.Medium;
    public bool DismissibleOnBackdropClick { get; set; } = false;
    public bool ShowCloseButton { get; set; } = true;
}

/// <summary>
/// Dialog result
/// </summary>
public class DialogResult
{
    public DialogResultType Type { get; set; }
    public object? Data { get; set; }
}

/// <summary>
/// Dialog result type
/// </summary>
public enum DialogResultType
{
    Positive,
    Negative,
    Neutral,
    Cancelled
}

/// <summary>
/// Service for managing dialogs programmatically
/// </summary>
public class DialogService
{
    private TaskCompletionSource<DialogResult>? _dialogTaskSource;
    private DialogOptions? _currentOptions;

    public event Func<DialogOptions, Task>? OnShowDialog;
    public event Func<Task>? OnCloseDialog;

    /// <summary>
    /// Show an alert dialog
    /// </summary>
    public async Task<DialogResult> ShowAlert(string title, string message)
    {
        var options = new DialogOptions
        {
            Title = title,
            Message = message,
            PositiveButtonText = "Ok",
            Size = DialogSize.Small
        };

        return await ShowDialog(options);
    }

    /// <summary>
    /// Show a confirmation dialog
    /// </summary>
    public async Task<DialogResult> ShowConfirmation(string title, string message)
    {
        var options = new DialogOptions
        {
            Title = title,
            Message = message,
            PositiveButtonText = "Sì",
            NegativeButtonText = "No",
            Size = DialogSize.Small
        };

        return await ShowDialog(options);
    }

    /// <summary>
    /// Show a custom dialog
    /// </summary>
    public async Task<DialogResult> ShowDialog(DialogOptions options)
    {
        _currentOptions = options;
        _dialogTaskSource = new TaskCompletionSource<DialogResult>();

        await (OnShowDialog?.Invoke(options) ?? Task.CompletedTask);

        return await _dialogTaskSource.Task;
    }

    /// <summary>
    /// Close the current dialog with result
    /// </summary>
    public async Task CloseDialog(DialogResultType resultType, object? data = null)
    {
        var result = new DialogResult
        {
            Type = resultType,
            Data = data
        };

        _dialogTaskSource?.SetResult(result);
        await (OnCloseDialog?.Invoke() ?? Task.CompletedTask);
    }

    /// <summary>
    /// Get current dialog options
    /// </summary>
    public DialogOptions? GetCurrentOptions() => _currentOptions;
}
