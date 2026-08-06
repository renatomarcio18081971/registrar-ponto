namespace RegistrarPonto.Application.Models.Api;

public sealed class RenovarTokenApiRequest
{
    public string Cpf { get; set; } = string.Empty;

    public string Cnpj { get; set; } = string.Empty;

    public Guid DeviceId { get; set; }
}
