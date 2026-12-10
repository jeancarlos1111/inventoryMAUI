using InventoryMAUI.Services;
using Microsoft.Extensions.Logging;
//using Microsoft.Maui.LifecycleEvents;
//using Microsoft.ML;

namespace InventoryMAUI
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

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
            builder.Logging.SetMinimumLevel(LogLevel.Trace);
#endif
            
            // Habilitar logging detallado para errores
            builder.Logging.AddFilter("Microsoft.AspNetCore.Components.WebView", LogLevel.Trace);
            builder.Services.AddSingleton<AppState>();
            builder.Services.AddSingleton<CsvImporter>();
            builder.Services.AddSingleton<MlEngine>();
            builder.Services.AddScoped<RecommendationService>();

#if ANDROID
            builder.ConfigureLifecycleEvents(events =>
            {
                events.AddAndroid(android => android
                    .OnCreate((activity, bundle) =>
                    {
                        // Solicitar permisos al crear la actividad
                    })
                );
            });
#endif

            return builder.Build();
        }
    }
}
