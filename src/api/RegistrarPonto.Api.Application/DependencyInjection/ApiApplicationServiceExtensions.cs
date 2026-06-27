using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Application.Mappings;
using RegistrarPonto.Api.Application.Services;
using RegistrarPonto.Api.Application.Services.Exportacao;

namespace RegistrarPonto.Api.Application.DependencyInjection;

/// <summary>
/// Registro de serviços da camada Application.
/// </summary>
public static class ApiApplicationServiceExtensions
{
    public static IServiceCollection AddApiApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<ExportacaoMappingProfile>());
        services.AddScoped<IEmpregadoService, EmpregadoService>();
        services.AddScoped<IMarcacaoService, MarcacaoService>();
        services.AddScoped<IExportacaoArquivoService, ExportacaoArquivoService>();
        services.AddSingleton<AfdArquivoGerador>();
        services.AddSingleton<IFormatoArquivoGerador>(sp => sp.GetRequiredService<AfdArquivoGerador>());
        return services;
    }
}

