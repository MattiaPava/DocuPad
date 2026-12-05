namespace Shared.Core.Extensions;

/// <summary>
/// Extension methods for common operations
/// </summary>
public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? value) => string.IsNullOrEmpty(value);
}
