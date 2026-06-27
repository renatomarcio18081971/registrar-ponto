namespace RegistrarPonto.Api.Application.DTOs.Exportacao;

/// <summary>
/// Dados do cabeçalho (registro tipo 1) para geração do AFD.
/// </summary>
public sealed class AfdCabecalhoParametros
{
    public string CnpjEmpregador { get; init; } = string.Empty;

    /// <summary>
    /// NSR do empregador (tabela empregador) para o registro tipo 2.
    /// </summary>
    public long NsrEmpregador { get; init; }

    public string RazaoSocial { get; init; } = string.Empty;

    public DateTime DataInicial { get; init; }

    public DateTime DataFinal { get; init; }

    public DateTime DataGeracao { get; init; } = DateTime.Now;
}
