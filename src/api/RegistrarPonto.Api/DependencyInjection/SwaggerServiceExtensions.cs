using Microsoft.OpenApi.Models;

namespace RegistrarPonto.Api.DependencyInjection;

/// <summary>
/// Registro do Swagger/OpenAPI para documentação da API.
/// </summary>
public static class SwaggerServiceExtensions
{
    public static IServiceCollection AddApiSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Registrar Ponto API",
                Version = "v1",
                Description = "Documentação da API de registro de ponto."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Informe o token JWT obtido em POST /api/Empregado/Ativar."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    public static WebApplication UseApiSwagger(this WebApplication app)
    {
        var swaggerEnabled = app.Configuration.GetValue("Swagger:Enabled", true);

        if (!swaggerEnabled)
        {
            return app;
        }

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Registrar Ponto API v1");
            options.RoutePrefix = "swagger";
            options.DocumentTitle = "Registrar Ponto API";
        });

        return app;
    }
}

