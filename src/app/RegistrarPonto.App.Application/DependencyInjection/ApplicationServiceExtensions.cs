using Microsoft.Extensions.DependencyInjection;
using RegistrarPonto.Application.Services;

namespace RegistrarPonto.Application.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<MarcacaoService>();
        services.AddSingleton<EmpregadoService>();
        services.AddSingleton<IMarcacaoSincronizacaoService, MarcacaoSincronizacaoService>();
        return services;
    }
}

