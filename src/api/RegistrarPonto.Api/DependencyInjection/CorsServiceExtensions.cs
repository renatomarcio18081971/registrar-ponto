namespace RegistrarPonto.Api.DependencyInjection;

/// <summary>
/// Registro da política de CORS da API.
/// </summary>
public static class CorsServiceExtensions
{
    public const string PolicyName = "RegistrarPontoCors";

    public static IServiceCollection AddApiCors(this IServiceCollection services, IConfiguration configuration)
    {
        var corsSettings = configuration.GetSection(Configuration.CorsSettings.SectionName)
            .Get<Configuration.CorsSettings>() ?? new Configuration.CorsSettings();

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                if (corsSettings.AllowAnyOrigin)
                {
                    policy.AllowAnyOrigin();
                }
                else if (corsSettings.AllowedOrigins.Length > 0)
                {
                    policy.WithOrigins(corsSettings.AllowedOrigins);
                }
                else
                {
                    policy.AllowAnyOrigin();
                }

                policy
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }
}
