using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Application.DTOs.Exportacao;

/// <summary>
/// Resultado da exportação de arquivo AFD.
/// </summary>
public sealed class ExportarArquivoAfdResult
{
    public required byte[] Conteudo { get; init; }

    public required string NomeArquivo { get; init; }

    public int QuantidadeRegistros { get; init; }
}
