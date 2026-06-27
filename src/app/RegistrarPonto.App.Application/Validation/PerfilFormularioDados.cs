namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Dados do formulário de perfil usados na validação antes de salvar.
/// </summary>
public sealed record PerfilFormularioDados(
    string Nome,
    string Cpf,
    string PisPasep,
    string CnpjEmpregador,
    string LatitudeTexto,
    string LongitudeTexto,
    string CercaVirtualTexto);
