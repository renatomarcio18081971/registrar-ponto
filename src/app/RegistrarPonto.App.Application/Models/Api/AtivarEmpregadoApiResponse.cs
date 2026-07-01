namespace RegistrarPonto.Application.Models.Api;

public sealed class AtivarEmpregadoApiResponse
{
    public Guid EmpregadoId { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}

