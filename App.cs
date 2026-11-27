namespace DocuPad;

using Shared.Infrastructure.Persistence;
using Features.Notes.Persistence.LocalDb;

public class App : Application
{
    public App()
    {
        MainPage = new BlazorWebViewPage();

        // Initialize local database on app startup
        InitializeDatabaseAsync();
    }

    private async void InitializeDatabaseAsync()
    {
        try
        {
            await Application.Current!.MainPage!.Dispatcher.DispatchAsync(async () =>
            {
                var serviceProvider = Application.Current!.Handler?.MauiContext?.Services;
                if (serviceProvider != null)
                {
                    // Get the LocalDbContext and initialize database with schema creation
                    var dbContext = serviceProvider.GetService<LocalDbContext>();
                    if (dbContext != null)
                    {
                        await serviceProvider.InitializeLocalDatabaseAsync(dbContext);
                        System.Diagnostics.Debug.WriteLine("Database initialized with schema created");
                    }
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
        }
    }
}
