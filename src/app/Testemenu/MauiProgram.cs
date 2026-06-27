using Microsoft.Extensions.Logging;
using Testemenu.Application.DependencyInjection;
using Testemenu.DependencyInjection;
using Testemenu.Infrastructure.DependencyInjection;

namespace Testemenu;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp(sp => new App(sp))
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services
            .AddPresentation()
            .AddApplication()
            .AddInfrastructure();

        return builder.Build();
    }
}
