using Microsoft.AspNetCore.Authorization;
using RegistrarPonto.Api.Authorization;

namespace RegistrarPonto.Api.DependencyInjection;

/// <summary>
/// Registro de políticas e handlers de autorização.
/// </summary>
public static class AuthorizationServiceExtensions
{
    public static IServiceCollection AddApiAuthorization(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IAuthorizationHandler, EmpregadoAutenticadoHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.EmpregadoValido, policy =>
                policy.Requirements.Add(new EmpregadoAutenticadoRequirement()));
        });

        return services;
    }
}

