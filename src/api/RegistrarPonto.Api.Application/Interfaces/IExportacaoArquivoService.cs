using RegistrarPonto.Api.Application.DTOs.Exportacao;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Caso de uso de exportação de arquivos.
/// </summary>
public interface IExportacaoArquivoService
{
    Task<ExportarArquivoAfdResult> ExportarArquivoAfdAsync(
        string? cpf,
        string? cnpj,
        DateTime? dataInicial,
        DateTime? dataFinal,
        CancellationToken cancellationToken = default);
}
