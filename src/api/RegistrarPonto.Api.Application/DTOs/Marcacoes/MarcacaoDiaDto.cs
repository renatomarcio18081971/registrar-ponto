namespace RegistrarPonto.Api.Application.DTOs.Marcacoes;

/// <summary>
/// Marcações agrupadas por dia com até quatro horários.
/// </summary>
public sealed class MarcacaoDiaDto
{
    public string Data { get; init; } = string.Empty;
    public string TipoMarcacao { get; init; } = string.Empty;
    public string Entrada { get; init; } = string.Empty;
    public string SaidaAlmoco { get; init; } = string.Empty;
    public string Retorno { get; init; } = string.Empty;
    public string Saida { get; init; } = string.Empty;
}
