namespace RegistrarPonto.Api.Application.DTOs.Marcacoes;

/// <summary>
/// Resposta do registro de marcação com data/hora do servidor.
/// </summary>
public sealed class RegistrarMarcacaoResponse
{
    public Guid MarcacaoId { get; init; }
    public DateTime DataMarcacao { get; init; }
    public string Mensagem { get; init; } = string.Empty;
}
