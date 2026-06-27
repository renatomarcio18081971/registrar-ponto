namespace RegistrarPonto.Application.Models;

/// <summary>
/// Resumo das marcações de um dia agrupadas por tipo para exibição em listagem.
/// </summary>
public sealed class MarcacaoDiaResumo
{
    public DateTime Data { get; init; }

    public bool MarcacaoCompleta { get; init; }

    public string Entrada { get; init; } = "—";

    public string SaidaAlmoco { get; init; } = "—";

    public string VoltaAlmoco { get; init; } = "—";

    public string SaidaFimDia { get; init; } = "—";
}
