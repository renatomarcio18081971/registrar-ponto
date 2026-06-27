using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Application.Models.Exportacao;

/// <summary>
/// Projeção de consulta para exportação AFD (empregados + marcacoes).
/// </summary>
public sealed class MarcacaoAfdConsulta
{
    public long Nsr { get; init; }

    public DateTime DataMarcacao { get; init; }

    public TipoMarcacao Tipo { get; init; }

    public string Cpf { get; init; } = string.Empty;

    public string PisPasep { get; init; } = string.Empty;

    public string CnpjEmpregador { get; init; } = string.Empty;

    public string RazaoSocialEmpregador { get; init; } = string.Empty;
}

