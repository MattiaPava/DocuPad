namespace DocuPad;

using Shared.Infrastructure.Persistence;
using Features.Notes.Persistence.LocalDb;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public class App : Application
{
    private bool _databaseInitialized;

    public App()
    {
        MainPage = new BlazorWebViewPage();
        MainPage.HandlerChanged += OnMainPageHandlerChanged;
    }

    private async void OnMainPageHandlerChanged(object? sender, EventArgs e)
    {
        if (_databaseInitialized || MainPage?.Handler?.MauiContext?.Services is not IServiceProvider serviceProvider)
            return;

        _databaseInitialized = true;
        try
        {
            await serviceProvider.InitializeLocalDatabaseAsync();

            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
            await EnsureCurrentSchemaAsync(dbContext);
        }
        catch (Exception ex)
        {
            _databaseInitialized = false;
            System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex}");
        }
    }

    private static async Task EnsureCurrentSchemaAsync(LocalDbContext dbContext)
    {
        await AddColumnIfMissingAsync(dbContext, "IsCompleted", "INTEGER NOT NULL DEFAULT 0");
        await AddColumnIfMissingAsync(dbContext, "BackgroundColor", "TEXT NULL");
        await AddColumnIfMissingAsync(dbContext, "IsMarkdown", "INTEGER NOT NULL DEFAULT 0");
    }

    private static async Task AddColumnIfMissingAsync(LocalDbContext dbContext, string columnName, string definition)
    {
        try
        {
            await dbContext.Database.ExecuteSqlRawAsync($"ALTER TABLE Notes ADD COLUMN {columnName} {definition}");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 1 && ex.Message.Contains("duplicate column", StringComparison.OrdinalIgnoreCase))
        {
        }
    }
}
