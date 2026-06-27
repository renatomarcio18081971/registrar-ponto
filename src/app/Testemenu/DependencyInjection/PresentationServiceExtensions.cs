using Microsoft.Extensions.DependencyInjection;
using Testemenu.ViewModels;

namespace Testemenu.DependencyInjection;

public static class PresentationServiceExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<AppShell>();

        services.AddTransient<MainPageViewModel>();
        services.AddTransient<MainPage>();

        services.AddTransient<PerfilViewModel>();
        services.AddTransient<PerfilPage>();

        return services;
    }
}
