namespace RegistrarPonto.Api.Application.DTOs.Exportacao;

/// <summary>
/// Parâmetros de consulta para exportação de arquivo AFD.
/// </summary>
public sealed class ExportarArquivoAfdRequest
{
    public string? Cpf { get; set; }

    public string? Cnpj { get; set; }

    public DateTime? DataInicial { get; set; }

    public DateTime? DataFinal { get; set; }
}
