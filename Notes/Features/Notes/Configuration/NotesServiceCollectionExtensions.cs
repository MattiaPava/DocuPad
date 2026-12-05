namespace Features.Notes.Configuration;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Features.Notes.Managers;
using Features.Notes.Repositories;
using Features.Notes.Services;
using Features.Notes.ViewModels;
using Features.Notes.Persistence.LocalDb;
using Features.Notes.Persistence.Repositories;
using Features.Notes.Persistence.Sync;
using Shared.Infrastructure.Persistence;

/// <summary>
/// Extension methods for registering Notes feature dependencies
/// </summary>
public static class NotesServiceCollectionExtensions
{
    /// <summary>
    /// Add Notes feature to service collection with hybrid local-first persistence
    /// </summary>
    public static IServiceCollection AddNotesFeature(this IServiceCollection services)
    {
        services.AddSingleton<CurrentUserContext>();

        // ========== LOCAL DATABASE SETUP ==========
        // Configure SQLite LocalDbContext for hybrid persistence using ILocalDbInitializer
        services.AddDbContext<LocalDbContext>((sp, options) =>
        {
            // Get the initializer to get the connection string
            var initializer = sp.GetRequiredService<ILocalDbInitializer>();
            var connectionString = initializer.GetConnectionString();

            // Configure SQLite with connection string from initializer
            options.UseSqlite(connectionString, sqliteOptions =>
            {
                sqliteOptions.CommandTimeout(30);
                sqliteOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            });
#if DEBUG
            options.EnableSensitiveDataLogging();
#endif
        });

        // ========== LOCAL REPOSITORIES ==========
        // Register local repositories for hybrid persistence
        services.AddScoped<ILocalNotebookRepository, LocalNotebookRepository>();
        services.AddScoped<ILocalNoteRepository, LocalNoteRepository>();

        // ========== SYNC MANAGEMENT ==========
        // Register sync configuration and manager
        services.AddSingleton(new SyncConfiguration
        {
            MaxRetryAttempts = 5,
            InitialRetryDelayMs = 500,
            ExponentialBackoffMultiplier = 2.0,
            BatchSync = true,
            BatchSize = 50,
            AutoResolveConflicts = true,
            ConflictResolutionStrategy = "local-first"
        });

        // Register sync manager (mock implementation for now, replace with cloud-specific later)
        services.AddScoped<ISyncManager, MockSyncManager>();

        // ========== DOMAIN REPOSITORIES ==========
        // The application service uses domain models, while SQLite uses local models.
        // Adapters keep that boundary explicit and make SQLite the source of truth.
        services.AddScoped<INotebookRepository, LocalNotebookRepositoryAdapter>();
        services.AddScoped<INoteRepository, LocalNoteRepositoryAdapter>();

        // ========== SERVICES ==========
        services.AddScoped<INoteService, NoteService>();

        // ========== MANAGERS ==========
        services.AddScoped<NoteManager>();

        // ========== MAPPERS ==========
        services.AddScoped<Mappers.NoteMapper>();

        // ========== VIEW MODELS ==========
        services.AddScoped<NotesViewModel>();
        services.AddScoped<NoteDetailViewModel>();
        services.AddScoped<NotebookViewModel>();
        services.AddScoped<NotebooksListViewModel>();
        services.AddScoped<NoteItemViewModel>();

        return services;
    }
}
