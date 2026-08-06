using RegistrarPonto.Api.Application.DTOs.Exportacao;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Caso de uso de exportação de arquivos.
/// </summary>
public interface IExportacaoArquivoService
{
    Task<ExportarArquivoAfdResult> ExportarArquivoAfdAsync(
        ExportarArquivoAfdRequest request,
        CancellationToken cancellationToken = default);
}
