using Microsoft.Extensions.Logging;
using SharedUI.Extensions;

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

            // Register Notes feature
            builder.Services.AddNotesFeature();

#if DEBUG
                builder.Services.AddBlazorWebViewDeveloperTools();
                builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
