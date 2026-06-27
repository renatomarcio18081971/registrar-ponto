using Microsoft.AspNetCore.Authorization;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;

namespace RegistrarPonto.Api.Authorization;

/// <summary>
/// Valida no banco se cpf, cnpj e deviceId do token pertencem a um empregado ativo.
/// </summary>
public sealed class EmpregadoAutenticadoHandler
    : AuthorizationHandler<EmpregadoAutenticadoRequirement>
{
    private readonly IEmpregadoRepository _empregadoRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public EmpregadoAutenticadoHandler(
        IEmpregadoRepository empregadoRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _empregadoRepository = empregadoRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        EmpregadoAutenticadoRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var cpf = DocumentoNormalizer.SomenteDigitos(context.User.FindFirst("cpf")?.Value ?? string.Empty);
        var cnpj = DocumentoNormalizer.SomenteDigitos(context.User.FindFirst("cnpj")?.Value ?? string.Empty);
        var deviceIdClaim = context.User.FindFirst("deviceId")?.Value;

        if (string.IsNullOrWhiteSpace(cpf)
            || string.IsNullOrWhiteSpace(cnpj)
            || string.IsNullOrWhiteSpace(deviceIdClaim)
            || !Guid.TryParse(deviceIdClaim, out var deviceId)
            || deviceId == Guid.Empty)
        {
            return;
        }

        var cancellationToken = _httpContextAccessor.HttpContext?.RequestAborted ?? CancellationToken.None;

        var empregado = await _empregadoRepository.ObterAtivoPorCredenciaisAsync(
            cpf,
            cnpj,
            deviceId,
            cancellationToken);

        if (empregado is not null)
        {
            context.Succeed(requirement);
        }
    }
}

