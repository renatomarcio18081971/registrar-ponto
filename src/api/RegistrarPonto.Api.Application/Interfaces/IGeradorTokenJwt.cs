namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Gera tokens JWT para empregados autenticados.
/// </summary>
public interface IGeradorTokenJwt
{
    string GerarToken(string cpf, string cnpj, Guid deviceId);
}
