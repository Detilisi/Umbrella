using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.Extensions.Logging;
using MauiClientApp.Services;
using Umbrella.Application;
using Umbrella.Infrastructure;
using Umbrella.Persistence;

namespace MauiClientApp;

public static class MauiProgram
{
    // New file name: the net8 build stored passwords with a weaker scheme, so it must not share this database.
    private const string DatabaseFileName = "umbrella-v2.db3";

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

        builder.Services
            .AddApplication()
            .AddInfrastructure()
            .AddPersistence(Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName));

        builder.Services.AddSingleton<ISpeechOutput, TextToSpeechOutput>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        // Runs once before the first window is shown, so the UI never reads an unmigrated schema.
        app.Services.MigrateDatabaseAsync().GetAwaiter().GetResult();

        return app;
    }
}
