namespace RegistrarPonto.Api.Application.DTOs.Marcacoes;

/// <summary>
/// Dados complementares enviados na marcação de ponto.
/// CPF, CNPJ e DeviceId são obtidos do token JWT autenticado.
/// </summary>
public sealed class DadosMarcacaoDto
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
