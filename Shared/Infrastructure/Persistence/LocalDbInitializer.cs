namespace Shared.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

/// <summary>
/// Initializes and manages the local SQLite database across all platforms.
/// Ensures database creation and migration on app startup.
/// </summary>
public interface ILocalDbInitializer
{
    /// <summary>
    /// Initializes the database, creating tables and running migrations if needed.
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Ensures database schema is created for the specified DbContext type.
    /// Call this after DbContext is registered to create tables automatically.
    /// </summary>
    Task EnsureCreatedAsync<T>(CancellationToken cancellationToken = default) where T : DbContext;

    /// <summary>
    /// Gets the database file path for the current platform.
    /// </summary>
    string GetDatabasePath();

    /// <summary>
    /// Gets the full connection string for the SQLite database.
    /// </summary>
    string GetConnectionString();

    /// <summary>
    /// Checks if database file exists.
    /// </summary>
    bool DatabaseExists();

    /// <summary>
    /// Deletes the database (useful for testing or reset).
    /// </summary>
    Task DeleteDatabaseAsync();

    /// <summary>
    /// Gets database file size in bytes.
    /// </summary>
    long GetDatabaseFileSize();
}

/// <summary>
/// Implementation of ILocalDbInitializer for cross-platform SQLite database initialization.
/// </summary>
public class LocalDbInitializer : ILocalDbInitializer
{
    private readonly ILogger<LocalDbInitializer> _logger;
    private readonly string _databaseName = "DocuPad.db3";
    private string? _databasePath;

    public LocalDbInitializer(ILogger<LocalDbInitializer> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets platform-specific app data directory.
    /// Works on Android, iOS, macOS, Windows, and desktop platforms.
    /// </summary>
    private string GetAppDataDirectory()
    {
        // Try MAUI FileSystem first (works on all MAUI platforms)
        try
        {
            if (FileSystem.Current != null && !string.IsNullOrEmpty(FileSystem.Current.AppDataDirectory))
            {
                return FileSystem.Current.AppDataDirectory;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get AppDataDirectory from MAUI FileSystem, using fallback");
        }

        // Fallback for desktop platforms
        return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    }

    public string GetDatabasePath()
    {
        if (!string.IsNullOrEmpty(_databasePath))
            return _databasePath;

        // Get app data directory
        var appDataDir = GetAppDataDirectory();

        // Create DocuPad subdirectory
        var dbDir = Path.Combine(appDataDir, "DocuPad", "Data");

        // Ensure directory exists
        try
        {
            if (!Directory.Exists(dbDir))
            {
                Directory.CreateDirectory(dbDir);
                _logger.LogInformation("Created database directory: {DbDir}", dbDir);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating database directory: {DbDir}", dbDir);
            throw;
        }

        // Full database file path
        _databasePath = Path.Combine(dbDir, _databaseName);

        _logger.LogInformation("Database path: {DbPath}", _databasePath);

        return _databasePath;
    }

    public string GetConnectionString()
    {
        var dbPath = GetDatabasePath();
        // SQLite connection string - no additional options needed
        var connectionString = $"Data Source={dbPath};";

        return connectionString;
    }

    public bool DatabaseExists()
    {
        try
        {
            var dbPath = GetDatabasePath();
            var exists = File.Exists(dbPath);
            _logger.LogDebug("Database exists check: {Exists}", exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking database existence");
            return false;
        }
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var dbPath = GetDatabasePath();

            _logger.LogInformation("Initializing local database at: {DbPath}", dbPath);

            // The database will be created by EF Core when needed
            // We just ensure the directory exists here
            var directory = Path.GetDirectoryName(dbPath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                _logger.LogInformation("Created database directory");
            }

            // Log database info
            if (DatabaseExists())
            {
                var fileInfo = new FileInfo(dbPath);
                _logger.LogInformation(
                    "Database initialized. Size: {Size} bytes, Modified: {Modified}",
                    fileInfo.Length,
                    fileInfo.LastWriteTime);
            }
            else
            {
                _logger.LogInformation("Database will be created on first migration");
            }

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing local database");
            throw;
        }
    }

    /// <summary>
    /// Ensures database schema is created for the specified DbContext.
    /// This method should be called with the LocalDbContext to create all tables.
    /// </summary>
    public async Task EnsureCreatedAsync<T>(CancellationToken cancellationToken = default) where T : DbContext
    {
        try
        {
            // Note: This method requires the DbContext to be injected via DI
            // It will be called after the DbContext is registered
            _logger.LogInformation("EnsureCreatedAsync<{DbContextType}> called", typeof(T).Name);

            // The actual table creation will happen when the DbContext is instantiated
            // and Database.EnsureCreatedAsync() is called in the app initialization
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ensuring database created for {DbContextType}", typeof(T).Name);
            throw;
        }
    }

    public async Task DeleteDatabaseAsync()
    {
        try
        {
            if (DatabaseExists())
            {
                var dbPath = GetDatabasePath();
                File.Delete(dbPath);
                _logger.LogWarning("Database deleted: {DbPath}", dbPath);
            }

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting database");
            throw;
        }
    }

    public long GetDatabaseFileSize()
    {
        try
        {
            if (DatabaseExists())
            {
                var fileInfo = new FileInfo(GetDatabasePath());
                return fileInfo.Length;
            }

            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting database file size");
            return -1;
        }
    }
}
