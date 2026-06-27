namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Consultas de dados para exportação de arquivos.
/// </summary>
public interface IExportacaoArquivoRepository
{
    Task<Models.Exportacao.EmpregadorAfdConsulta?> ObterEmpregadorParaAfdAsync(
        string cnpj,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Models.Exportacao.MarcacaoAfdConsulta>> ListarMarcacoesParaAfdAsync(
        string cpf,
        string cnpj,
        DateTime dataInicial,
        DateTime dataFinal,
        CancellationToken cancellationToken = default);
}
