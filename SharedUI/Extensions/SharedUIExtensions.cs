namespace SharedUI.Extensions;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using SharedUI.Components;
using SharedUI.Services;

/// <summary>
/// Extension methods for registering SharedUI components in dependency injection
/// </summary>
public static class SharedUIExtensions
{
    /// <summary>
    /// Add SharedUI services to the dependency injection container
    /// </summary>
    public static IServiceCollection AddSharedUIComponents(this IServiceCollection services)
    {
        services.AddScoped<SnackbarService>();
        services.AddScoped<DialogService>();
        services.AddScoped<ResponsiveService>();
        services.AddScoped<ValidationService>();
        return services;
    }
}

