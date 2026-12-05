namespace Shared.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Extension methods for registering local database services.
/// </summary>
public static class SharedPersistenceExtensions
{
    /// <summary>
    /// Adds local database initialization and query services to the DI container.
    /// Call this in MauiProgram.cs: builder.Services.AddLocalDatabaseServices();
    /// </summary>
    public static IServiceCollection AddLocalDatabaseServices(this IServiceCollection services)
    {
        // Register the local database initializer
        services.AddSingleton<ILocalDbInitializer, LocalDbInitializer>();

        return services;
    }

    /// <summary>
    /// Initializes the local database on app startup and creates all tables.
    /// Call this in App.xaml.cs or during app initialization.
    /// Pass the DbContext instance to create tables if needed.
    /// </summary>
    public static async Task InitializeLocalDatabaseAsync(this IServiceProvider serviceProvider, DbContext? dbContext = null)
    {
        try
        {
            var initializer = serviceProvider.GetRequiredService<ILocalDbInitializer>();
            await initializer.InitializeAsync();

            // If DbContext is provided, ensure database schema is created
            if (dbContext != null)
            {
                await dbContext.Database.EnsureCreatedAsync();
            }
        }
        catch (Exception ex)
        {
            var logger = serviceProvider.GetService<ILogger<ILocalDbInitializer>>();
            logger?.LogError(ex, "Failed to initialize local database");
            throw;
        }
    }

    /// <summary>
    /// Configures DbContext to use the local SQLite database.
    /// Use in your DbContext configuration:
    /// options.UseSqliteDatabase(serviceProvider, "DocuPad.db3")
    /// </summary>
    public static DbContextOptionsBuilder UseSqliteDatabase(
        this DbContextOptionsBuilder options,
        IServiceProvider serviceProvider,
        string? databaseName = null)
    {
        var initializer = serviceProvider.GetRequiredService<ILocalDbInitializer>();
        var connectionString = initializer.GetConnectionString();

        return options.UseSqlite(connectionString);
    }

    /// <summary>
    /// Configures DbContext<T> to use the local SQLite database.
    /// </summary>
    public static DbContextOptionsBuilder<T> UseSqliteDatabase<T>(
        this DbContextOptionsBuilder<T> options,
        IServiceProvider serviceProvider,
        string? databaseName = null) where T : DbContext
    {
        var initializer = serviceProvider.GetRequiredService<ILocalDbInitializer>();
        var connectionString = initializer.GetConnectionString();

        return options.UseSqlite(connectionString);
    }
}
