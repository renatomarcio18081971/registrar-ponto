namespace RegistrarPonto.Api.Application.Models.Exportacao;

/// <summary>
/// Dados do empregador para o registro tipo 2 do AFD.
/// </summary>
public sealed class EmpregadorAfdConsulta
{
    public long Nsr { get; init; }

    public string Cnpj { get; init; } = string.Empty;

    public string RazaoSocial { get; init; } = string.Empty;
}
