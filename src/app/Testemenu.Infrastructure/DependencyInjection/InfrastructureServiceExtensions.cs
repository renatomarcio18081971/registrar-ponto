using Microsoft.Extensions.DependencyInjection;
using Testemenu.Core.Repositories;
using Testemenu.Infrastructure.Persistence;

namespace Testemenu.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPerfilRepository, InMemoryPerfilRepository>();
        return services;
    }
}
