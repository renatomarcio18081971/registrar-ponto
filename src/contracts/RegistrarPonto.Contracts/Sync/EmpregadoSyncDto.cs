namespace RegistrarPonto.Contracts.Sync;

/// <summary>
/// Contrato de sincronização de empregado entre app e API.
/// </summary>
public sealed class EmpregadoSyncDto
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Cpf { get; init; } = string.Empty;
    public string PisPasep { get; init; } = string.Empty;
    public string CnpjEmpregador { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public int CercaVirtual { get; init; }
    public Guid DeviceId { get; init; }
}

