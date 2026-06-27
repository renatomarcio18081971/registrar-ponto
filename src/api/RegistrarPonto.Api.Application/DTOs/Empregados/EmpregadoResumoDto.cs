namespace RegistrarPonto.Api.Application.DTOs.Empregados;

/// <summary>
/// Resumo de empregado para listagem.
/// </summary>
public sealed class EmpregadoResumoDto
{
    public string NomeEmpregado { get; init; } = string.Empty;
    public string Cpf { get; init; } = string.Empty;
}

