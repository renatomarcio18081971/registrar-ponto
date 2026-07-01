namespace RegistrarPonto.Api.Application.DTOs.Marcacoes;

/// <summary>
/// Resposta do registro de marcação com data/hora do servidor.
/// </summary>
public sealed class RegistrarMarcacaoResponse
{
    public Guid MarcacaoId { get; set; }
    public DateTime DataMarcacao { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}
