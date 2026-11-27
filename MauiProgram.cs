using Microsoft.Extensions.Logging;
using SharedUI.Extensions;
using Shared.Infrastructure.Persistence;

namespace DocuPad
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddSharedUIComponents();

            // Register shared services
            builder.Services.AddScoped<ILoggerService, ConsoleLoggerService>();

            // Register local database services (SQLite initialization)
            builder.Services.AddLocalDatabaseServices();

            // Register Notes feature (includes LocalDbContext configuration)
            builder.Services.AddNotesFeature();

#if DEBUG
                builder.Services.AddBlazorWebViewDeveloperTools();
                builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
