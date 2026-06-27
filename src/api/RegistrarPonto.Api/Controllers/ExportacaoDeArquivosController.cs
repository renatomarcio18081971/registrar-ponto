using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Authorization;
using RegistrarPonto.Api.Services;

namespace RegistrarPonto.Api.Controllers;

/// <summary>
/// Endpoints de exportação de arquivos (AFD e futuros formatos).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class ExportacaoDeArquivosController : ControllerBase
{
    private readonly IExportacaoArquivoService _exportacaoArquivoService;
    private readonly JwtTokenService _jwtTokenService;

    public ExportacaoDeArquivosController(
        IExportacaoArquivoService exportacaoArquivoService,
        JwtTokenService jwtTokenService)
    {
        _exportacaoArquivoService = exportacaoArquivoService;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>
    /// Exporta marcações de ponto no padrão AFD (Arquivo Fonte de Dados) em TXT.
    /// CPF e CNPJ são obtidos do token JWT no cabeçalho Authorization.
    /// </summary>
    [HttpGet("ExportarArquivoAFD")]
    [Authorize(Policy = AuthorizationPolicies.EmpregadoValido)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportarArquivoAFD(
        [FromQuery] DateTime? dataInicial,
        [FromQuery] DateTime? dataFinal,
        CancellationToken cancellationToken)
    {
        var credenciais = _jwtTokenService.ObterCredenciaisDoToken(User);
        if (credenciais is null)
        {
            return Unauthorized(new { error = "Token JWT inválido ou incompleto." });
        }

        var (cpf, cnpj) = credenciais.Value;

        return await ExportarArquivoAfdInternoAsync(cpf, cnpj, dataInicial, dataFinal, cancellationToken);
    }

    /// <summary>
    /// Exporta marcações de ponto no padrão AFD (Arquivo Fonte de Dados) em TXT.
    /// Não exige autenticação; CPF, CNPJ e período são informados via query string.
    /// </summary>
    [HttpGet("ExportarArquivoAFDPublico")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> ExportarArquivoAFDPublico(
        [FromQuery] string? cpf,
        [FromQuery] string? cnpj,
        [FromQuery] DateTime? dataInicial,
        [FromQuery] DateTime? dataFinal,
        CancellationToken cancellationToken) =>
        ExportarArquivoAfdInternoAsync(cpf, cnpj, dataInicial, dataFinal, cancellationToken);

    private async Task<IActionResult> ExportarArquivoAfdInternoAsync(
        string? cpf,
        string? cnpj,
        DateTime? dataInicial,
        DateTime? dataFinal,
        CancellationToken cancellationToken)
    {
        var resultado = await _exportacaoArquivoService.ExportarArquivoAfdAsync(
            cpf,
            cnpj,
            dataInicial,
            dataFinal,
            cancellationToken);

        return File(resultado.Conteudo, "text/plain", resultado.NomeArquivo);
    }
}

