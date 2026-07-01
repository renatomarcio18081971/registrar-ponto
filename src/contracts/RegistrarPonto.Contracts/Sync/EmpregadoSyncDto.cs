namespace RegistrarPonto.Contracts.Sync;

/// <summary>
/// Contrato de sincronização de empregado entre app e API.
/// </summary>
public sealed class EmpregadoSyncDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string PisPasep { get; set; } = string.Empty;
    public string CnpjEmpregador { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int CercaVirtual { get; set; }
    public Guid DeviceId { get; set; }
}

