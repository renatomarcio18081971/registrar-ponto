namespace RegistrarPonto.Application.Abstractions;

/// <summary>
/// Armazena o token JWT retornado pela API após ativação ou renovação.
/// </summary>
public interface IApiTokenStore
{
    string? ObterToken();
    void SalvarToken(string token);
    void LimparToken();
}
