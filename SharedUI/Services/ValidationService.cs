namespace SharedUI.Services;

using System.Text.RegularExpressions;
using SharedUI.Components;

/// <summary>
/// Service for validating input fields
/// </summary>
public class ValidationService
{
    /// <summary>
    /// Validate email format
    /// </summary>
    public ValidationResult ValidateEmail(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new ValidationResult { IsValid = false, ErrorMessage = "Email is required" };

        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        var isValid = Regex.IsMatch(value, emailPattern);

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : "Invalid email format"
        };
    }

    /// <summary>
    /// Validate required field
    /// </summary>
    public ValidationResult ValidateRequired(string? value, string fieldName = "Field")
    {
        var isValid = !string.IsNullOrWhiteSpace(value);

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : $"{fieldName} is required"
        };
    }

    /// <summary>
    /// Validate minimum length
    /// </summary>
    public ValidationResult ValidateMinLength(string? value, int minLength, string fieldName = "Field")
    {
        if (string.IsNullOrEmpty(value))
            return new ValidationResult { IsValid = false, ErrorMessage = $"{fieldName} is required" };

        var isValid = value.Length >= minLength;

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : $"{fieldName} must be at least {minLength} characters"
        };
    }

    /// <summary>
    /// Validate maximum length
    /// </summary>
    public ValidationResult ValidateMaxLength(string? value, int maxLength, string fieldName = "Field")
    {
        if (string.IsNullOrEmpty(value))
            return new ValidationResult { IsValid = true };

        var isValid = value.Length <= maxLength;

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : $"{fieldName} must not exceed {maxLength} characters"
        };
    }

    /// <summary>
    /// Validate number range
    /// </summary>
    public ValidationResult ValidateNumberRange(string? value, int min, int max, string fieldName = "Field")
    {
        if (!int.TryParse(value, out var number))
            return new ValidationResult { IsValid = false, ErrorMessage = $"{fieldName} must be a valid number" };

        var isValid = number >= min && number <= max;

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : $"{fieldName} must be between {min} and {max}"
        };
    }

    /// <summary>
    /// Validate URL format
    /// </summary>
    public ValidationResult ValidateUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new ValidationResult { IsValid = false, ErrorMessage = "URL is required" };

        var urlPattern = @"^https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)$";
        var isValid = Regex.IsMatch(value, urlPattern);

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : "Invalid URL format"
        };
    }

    /// <summary>
    /// Validate phone number (basic international format)
    /// </summary>
    public ValidationResult ValidatePhoneNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new ValidationResult { IsValid = false, ErrorMessage = "Phone number is required" };

        var phonePattern = @"^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$";
        var isValid = Regex.IsMatch(value, phonePattern);

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : "Invalid phone number format"
        };
    }

    /// <summary>
    /// Validate custom pattern (regex)
    /// </summary>
    public ValidationResult ValidatePattern(string? value, string pattern, string errorMessage = "Invalid format")
    {
        if (string.IsNullOrWhiteSpace(value))
            return new ValidationResult { IsValid = false, ErrorMessage = "Value is required" };

        var isValid = Regex.IsMatch(value, pattern);

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : errorMessage
        };
    }

    /// <summary>
    /// Validate that two fields match (e.g., password confirmation)
    /// </summary>
    public ValidationResult ValidateMatch(string? value1, string? value2, string fieldName = "Fields")
    {
        var isValid = value1 == value2;

        return new ValidationResult
        {
            IsValid = isValid,
            ErrorMessage = isValid ? null : $"{fieldName} do not match"
        };
    }
}
