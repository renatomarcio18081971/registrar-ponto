using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RegistrarPonto.Api.Controllers;

/// <summary>
/// Metadados da API em execução (útil para validar deploy).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public sealed class InfoController : ControllerBase
{
    /// <summary>
    /// Retorna versão e contrato atual do endpoint de registro de ponto.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Obter()
    {
        return Ok(new
        {
            name = "RegistrarPonto.Api",
            version = typeof(InfoController).Assembly.GetName().Version?.ToString() ?? "unknown",
            registrarPayload = "token-only"
        });
    }
}
