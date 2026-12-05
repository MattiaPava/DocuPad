namespace Shared.Infrastructure.Services.Logging;

/// <summary>
/// Logging service interface
/// </summary>
public interface ILoggerService
{
    /// <summary>
    /// Log an information message
    /// </summary>
    void LogInfo(string message);

    /// <summary>
    /// Log a warning message
    /// </summary>
    void LogWarning(string message);

    /// <summary>
    /// Log an error message
    /// </summary>
    void LogError(string message);

    /// <summary>
    /// Log a debug message
    /// </summary>
    void LogDebug(string message);

    /// <summary>
    /// Log an exception
    /// </summary>
    void LogException(Exception exception, string? message = null);
}
