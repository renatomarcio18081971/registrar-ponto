using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistrarPonto.Api.Application.DTOs.Marcacoes;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Authorization;
using RegistrarPonto.Api.Services;

namespace RegistrarPonto.Api.Controllers;

/// <summary>
/// Endpoints de consulta e registro de marcações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class MarcacaoController : ControllerBase
{
    private readonly IMarcacaoService _marcacaoService;
    private readonly JwtTokenService _jwtTokenService;

    public MarcacaoController(IMarcacaoService marcacaoService, JwtTokenService jwtTokenService)
    {
        _marcacaoService = marcacaoService;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>
    /// Retorna as marcações agrupadas por dia para o CPF/CNPJ informado.
    /// </summary>
    [HttpGet("TodasMarcacoes")]
    //[Authorize(Policy = AuthorizationPolicies.EmpregadoValido)]
    [ProducesResponseType(typeof(IReadOnlyList<MarcacaoDiaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TodasMarcacoes(
        [FromQuery] string cpf,
        [FromQuery] string cnpj,
        CancellationToken cancellationToken)
    {
        //if (!_jwtTokenService.RequisicaoCorrespondeAoToken(cpf, cnpj, User))
        //{
        //    return Unauthorized(new { error = "Token JWT não corresponde ao CPF/CNPJ informado." });
        //}

        var marcacoes = await _marcacaoService.ListarPorCpfCnpjAsync(cpf, cnpj, cancellationToken);
        return Ok(marcacoes);
    }

    /// <summary>
    /// Registra uma marcação de ponto usando a data/hora informada pelo app ou, se omitida, a do servidor.
    /// </summary>
    [HttpPost("Registrar")]
    [Authorize(Policy = AuthorizationPolicies.EmpregadoValido)]
    [ProducesResponseType(typeof(RegistrarMarcacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarMarcacaoRequest request,
        CancellationToken cancellationToken)
    {
        var credenciais = _jwtTokenService.ObterCredenciaisDoToken(User);
        if (credenciais is null)
        {
            return Unauthorized(new { error = "Token JWT inválido ou incompleto." });
        }

        var (cpf, cnpj) = credenciais.Value;
        var resposta = await _marcacaoService.RegistrarAsync(request, cpf, cnpj, cancellationToken);
        return Ok(resposta);
    }
}

