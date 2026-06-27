namespace RegistrarPonto.Application.Models.Api;

public sealed class AtivarEmpregadoApiResponse
{
    public Guid EmpregadoId { get; init; }
    public string Mensagem { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}

