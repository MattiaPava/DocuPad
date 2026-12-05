namespace Shared.Infrastructure.Services.Logging;

/// <summary>
/// Mock implementation of ILoggerService for testing
/// </summary>
public class ConsoleLoggerService : ILoggerService
{
    public void LogInfo(string message)
    {
        Console.WriteLine($"[INFO] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {message}");
    }

    public void LogWarning(string message)
    {
        Console.WriteLine($"[WARN] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {message}");
    }

    public void LogError(string message)
    {
        Console.WriteLine($"[ERROR] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {message}");
    }

    public void LogDebug(string message)
    {
#if DEBUG
        Console.WriteLine($"[DEBUG] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {message}");
#endif
    }

    public void LogException(Exception exception, string? message = null)
    {
        var msg = message ?? exception.Message;
        Console.WriteLine($"[EXCEPTION] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {msg}");
        Console.WriteLine($"Exception: {exception}");
    }
}
