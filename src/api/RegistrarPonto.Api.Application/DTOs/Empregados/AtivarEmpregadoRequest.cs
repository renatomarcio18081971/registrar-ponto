namespace RegistrarPonto.Api.Application.DTOs.Empregados;

/// <summary>
/// Payload para ativação de empregado pelo app mobile.
/// </summary>
public sealed class AtivarEmpregadoRequest
{
    public Guid Id { get; init; }

    public string Nome { get; init; } = string.Empty;

    public string Cpf { get; init; } = string.Empty;

    public string PisPasep { get; init; } = string.Empty;

    public string Cnpj { get; init; } = string.Empty;

    public double Latitude { get; init; }

    public double Longitude { get; init; }

    public int CercaVirtual { get; init; }

    public Guid DeviceId { get; init; }
}

