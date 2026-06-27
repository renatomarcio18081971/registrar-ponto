namespace RegistrarPonto.Api.Application.DTOs.Empregados;

/// <summary>
/// Payload para renovação do token JWT.
/// </summary>
public sealed class RenovarTokenRequest
{
    public string Cpf { get; init; } = string.Empty;

    public string Cnpj { get; init; } = string.Empty;

    public Guid DeviceId { get; init; }
}

