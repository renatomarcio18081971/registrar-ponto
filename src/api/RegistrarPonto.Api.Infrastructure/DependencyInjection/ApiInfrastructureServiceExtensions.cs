using Microsoft.Extensions.DependencyInjection;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Infrastructure.Data;
using RegistrarPonto.Api.Infrastructure.Repositories;

namespace RegistrarPonto.Api.Infrastructure.DependencyInjection;

/// <summary>
/// Registro de persistência e integrações da camada Infrastructure.
/// </summary>
public static class ApiInfrastructureServiceExtensions
{
    public static IServiceCollection AddApiInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, MySqlConnectionFactory>();
        services.AddScoped<IEmpregadoRepository, EmpregadoRepository>();
        services.AddScoped<IMarcacaoRepository, MarcacaoRepository>();
        services.AddScoped<IExportacaoArquivoRepository, ExportacaoArquivoRepository>();
        return services;
    }
}

