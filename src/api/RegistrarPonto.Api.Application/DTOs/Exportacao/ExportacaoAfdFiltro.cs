namespace RegistrarPonto.Api.Application.DTOs.Exportacao;

/// <summary>
/// Filtro validado para consultas de exportação AFD.
/// </summary>
public sealed record ExportacaoAfdFiltro(
    string Cpf,
    string Cnpj,
    DateTime DataInicial,
    DateTime DataFinal);
