using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistrarPonto.Api.Application.DTOs.Empregados;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Authorization;
using RegistrarPonto.Api.Services;

namespace RegistrarPonto.Api.Controllers;

/// <summary>
/// Endpoints de gestão de empregados.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class EmpregadoController : ControllerBase
{
    private readonly IEmpregadoService _empregadoService;
    private readonly JwtTokenService _jwtTokenService;

    public EmpregadoController(IEmpregadoService empregadoService, JwtTokenService jwtTokenService)
    {
        _empregadoService = empregadoService;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>
    /// Inclui um novo empregado com dados do perfil, CPF, CNPJ do empregador e identificador do dispositivo.
    /// </summary>
    [HttpPost("Ativar")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Ativar(
        [FromBody] AtivarEmpregadoRequest request,
        CancellationToken cancellationToken)
    {
        var resposta = await _empregadoService.AtivarAsync(
            request.Id.ToString(),
            request.Nome,
            request.Cpf,
            request.PisPasep,
            request.Cnpj,
            request.Latitude,
            request.Longitude,
            request.CercaVirtual,
            request.DeviceId.ToString(),
            _jwtTokenService.GerarToken,
            cancellationToken);

        return Ok(resposta);
    }

    /// <summary>
    /// Renova o token JWT validando CPF, CNPJ e DeviceId na base de dados.
    /// </summary>
    [HttpPost("RenovarToken")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RenovarToken(
        [FromBody] RenovarTokenRequest request,
        CancellationToken cancellationToken)
    {
        var resposta = await _empregadoService.RenovarTokenAsync(
            request.Cpf,
            request.Cnpj,
            request.DeviceId.ToString(),
            _jwtTokenService.GerarToken,
            cancellationToken);

        return Ok(resposta);
    }

    /// <summary>
    /// Lista todos os empregados ativos de um CNPJ empregador.
    /// </summary>
    [HttpGet("TodosEmpregados")]
    [Authorize(Policy = AuthorizationPolicies.EmpregadoValido)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TodosEmpregados(
        [FromQuery] string cnpj,
        CancellationToken cancellationToken)
    {
        if (!_jwtTokenService.CnpjCorrespondeAoToken(cnpj, User))
        {
            return Unauthorized(new { error = "Token JWT não corresponde ao CNPJ informado." });
        }

        var empregados = await _empregadoService.ListarPorCnpjAsync(cnpj, cancellationToken);
        return Ok(empregados);
    }

    /// <summary>
    /// Exclui logicamente um empregado. Requer JWT válido no cabeçalho Authorization.
    /// </summary>
    [HttpDelete("Excluir")]
    [Authorize(Policy = AuthorizationPolicies.EmpregadoValido)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(
        [FromQuery] string cnpj,
        [FromQuery] string cpf,
        CancellationToken cancellationToken)
    {
        if (!_jwtTokenService.RequisicaoCorrespondeAoToken(cpf, cnpj, User))
        {
            return Unauthorized(new { error = "Token JWT não corresponde ao CPF/CNPJ informado." });
        }

        await _empregadoService.ExcluirLogicamenteAsync(cnpj, cpf, cancellationToken);
        return NoContent();
    }
}

