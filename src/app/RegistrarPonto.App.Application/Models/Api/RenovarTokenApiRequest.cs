namespace RegistrarPonto.Application.Models.Api;

public sealed class RenovarTokenApiRequest
{
    public string Cpf { get; init; } = string.Empty;

    public string Cnpj { get; init; } = string.Empty;

    public Guid DeviceId { get; init; }
}
