using Microsoft.Extensions.DependencyInjection;
using Testemenu.Application.Services;

namespace Testemenu.Application.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IPerfilAppService, PerfilAppService>();
        return services;
    }
}
