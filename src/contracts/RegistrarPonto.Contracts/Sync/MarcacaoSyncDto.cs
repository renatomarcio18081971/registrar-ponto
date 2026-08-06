using RegistrarPonto.Contracts.Enums;

namespace RegistrarPonto.Contracts.Sync;

/// <summary>
/// Contrato de sincronização de marcação entre app e API.
/// </summary>
public sealed class MarcacaoSyncDto
{
    public Guid Id { get; set; }
    public Guid EmpregadoId { get; set; }
    public TipoMarcacaoSync Tipo { get; set; }
    public DateTime DataMarcacao { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public Guid DeviceId { get; set; }
}

