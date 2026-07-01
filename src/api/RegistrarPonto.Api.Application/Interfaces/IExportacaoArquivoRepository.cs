using RegistrarPonto.Api.Application.DTOs.Exportacao;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Consultas de dados para exportação de arquivos.
/// </summary>
public interface IExportacaoArquivoRepository
{
    Task<Models.Exportacao.EmpregadorAfdConsulta?> ObterEmpregadorParaAfdAsync(
        string cnpj,
        CancellationToken cancellationToken = default);

    Task<List<Models.Exportacao.MarcacaoAfdConsulta>> ListarMarcacoesParaAfdAsync(
        ExportacaoAfdFiltro filtro,
        CancellationToken cancellationToken = default);
}
