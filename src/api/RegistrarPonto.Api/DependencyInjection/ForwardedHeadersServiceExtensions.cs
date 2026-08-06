using Microsoft.AspNetCore.HttpOverrides;

namespace RegistrarPonto.Api.DependencyInjection;

/// <summary>
/// Cabeçalhos repassados pelo proxy reverso (Nginx).
/// </summary>
public static class ForwardedHeadersServiceExtensions
{
    public static IServiceCollection AddApiForwardedHeaders(this IServiceCollection services)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor
                | ForwardedHeaders.XForwardedProto
                | ForwardedHeaders.XForwardedHost;

            options.KnownNetworks.Clear();
            options.KnownProxies.Clear();
        });

        return services;
    }

    public static WebApplication UseApiForwardedHeaders(this WebApplication app)
    {
        app.UseForwardedHeaders();
        return app;
    }
}
