using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Configuration;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Services;
using RegistrarPonto.Infrastructure.Api;
using RegistrarPonto.Infrastructure.Persistence;
using RegistrarPonto.Infrastructure.Repositories;

namespace RegistrarPonto.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<AppDatabase>();
        services.AddSingleton<IAppDatabaseInitializer>(sp => sp.GetRequiredService<AppDatabase>());
        services.AddSingleton<IEmpregadoRepository, EmpregadoRepository>();
        services.AddSingleton<IMarcacaoRepository, MarcacaoRepository>();
        services.AddSingleton<IEmpregadoApiSincronizacaoService, EmpregadoApiSincronizacaoService>();

        services.AddSingleton<IApiHttpMessageHandlerFactory, DefaultApiHttpMessageHandlerFactory>();

        services.Configure<ApiOptions>(configuration.GetSection(ApiOptions.SectionName));
        services.PostConfigure<ApiOptions>(options =>
        {
            if (string.IsNullOrWhiteSpace(options.BaseUrl))
            {
                options.BaseUrl = ApiUrlResolver.ObterBaseUrlPadrao();
            }
            else
            {
                options.BaseUrl = options.BaseUrl.TrimEnd('/');
            }
        });

        services.AddHttpClient<IAutenticacaoService, ApiAutenticacaoService>()
            .ConfigureApiHttpHandler()
            .ConfigureApiHttpTimeout();
        services.AddHttpClient<IPontoRegistroService, ApiPontoRegistroService>()
            .ConfigureApiHttpHandler()
            .ConfigureApiHttpTimeout();
        services.AddHttpClient<IApiDisponibilidadeService, ApiDisponibilidadeService>()
            .ConfigureApiHttpHandler()
            .ConfigureApiHttpTimeout();

        return services;
    }

    private static IHttpClientBuilder ConfigureApiHttpHandler(this IHttpClientBuilder builder) =>
        builder.ConfigurePrimaryHttpMessageHandler(sp =>
            sp.GetRequiredService<IApiHttpMessageHandlerFactory>().Create());

    private static IHttpClientBuilder ConfigureApiHttpTimeout(this IHttpClientBuilder builder) =>
        builder.ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(15));
}

