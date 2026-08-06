namespace RegistrarPonto.Application.Models.Api;

public sealed class RegistrarMarcacaoApiResponse
{
    public Guid MarcacaoId { get; set; }
    public DateTime DataMarcacao { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}
