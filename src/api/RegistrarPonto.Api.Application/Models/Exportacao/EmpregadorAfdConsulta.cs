namespace RegistrarPonto.Api.Application.Models.Exportacao;

/// <summary>
/// Dados do empregador para o registro tipo 2 do AFD.
/// </summary>
public sealed class EmpregadorAfdConsulta
{
    public long Nsr { get; set; }

    public string Cnpj { get; set; } = string.Empty;

    public string RazaoSocial { get; set; } = string.Empty;
}
