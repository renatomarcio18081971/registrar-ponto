namespace RegistrarPonto.Application.Models.Api;

public sealed class RegistrarMarcacaoApiResponse
{
    public Guid MarcacaoId { get; init; }
    public DateTime DataMarcacao { get; init; }
    public string Mensagem { get; init; } = string.Empty;
}
