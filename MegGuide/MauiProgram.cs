using MegGuide.Services;
using MegGuide.Shared.Services;
using Microsoft.Extensions.Logging;

namespace MegGuide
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

            // Add device-specific services used by the MegGuide.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            
            // Add MegGuide services
            builder.Services.AddSingleton<IDataService, DataService>();
            builder.Services.AddSingleton<IImageService, ImageService>();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
