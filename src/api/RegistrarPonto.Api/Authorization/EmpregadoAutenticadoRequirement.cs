using Microsoft.AspNetCore.Authorization;

namespace RegistrarPonto.Api.Authorization;

/// <summary>
/// Exige empregado ativo correspondente às claims do token JWT.
/// </summary>
public sealed class EmpregadoAutenticadoRequirement : IAuthorizationRequirement
{
}

