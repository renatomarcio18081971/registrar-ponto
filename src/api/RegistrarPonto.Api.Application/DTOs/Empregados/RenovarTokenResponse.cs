namespace RegistrarPonto.Api.Application.DTOs.Empregados;

/// <summary>
/// Resposta da renovação de token JWT.
/// </summary>
public sealed class RenovarTokenResponse
{
    public Guid EmpregadoId { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}

