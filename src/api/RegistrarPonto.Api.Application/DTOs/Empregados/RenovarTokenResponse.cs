namespace RegistrarPonto.Api.Application.DTOs.Empregados;

/// <summary>
/// Resposta da renovação de token JWT.
/// </summary>
public sealed class RenovarTokenResponse
{
    public Guid EmpregadoId { get; init; }
    public string Mensagem { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}

