namespace RegistrarPonto.Api.Application.DTOs.Empregados;

/// <summary>
/// Resposta da ativação de empregado.
/// </summary>
public sealed class AtivarEmpregadoResponse
{
    public Guid EmpregadoId { get; init; }
    public string Mensagem { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}

