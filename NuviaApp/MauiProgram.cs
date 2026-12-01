using Microsoft.Extensions.Logging;
using NuviaApp.Services;

namespace NuviaApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        builder.Services.AddSingleton<NuviaApiClient>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
