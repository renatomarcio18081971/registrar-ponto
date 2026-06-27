using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Application.DTOs.Exportacao;

/// <summary>
/// Linha de marcação pronta para formatação no layout AFD.
/// </summary>
public sealed class AfdRegistroLinhaDto
{
    public long Nsr { get; init; }

    public DateTime DataMarcacao { get; init; }

    public TipoMarcacao TipoMarcacao { get; init; }

    /// <summary>
    /// PIS/PASEP do trabalhador (11 dígitos).
    /// </summary>
    public string PisTrabalhador { get; init; } = string.Empty;

    /// <summary>
    /// CNPJ ou CPF do empregador (14 dígitos).
    /// </summary>
    public string IdentificacaoEmpregador { get; init; } = string.Empty;
}
