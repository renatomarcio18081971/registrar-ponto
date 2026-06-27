using RegistrarPonto.Contracts.Enums;

namespace RegistrarPonto.Contracts.Sync;

/// <summary>
/// Contrato de sincronização de marcação entre app e API.
/// </summary>
public sealed class MarcacaoSyncDto
{
    public Guid Id { get; init; }
    public Guid EmpregadoId { get; init; }
    public TipoMarcacaoSync Tipo { get; init; }
    public DateTime DataMarcacao { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public Guid DeviceId { get; init; }
}

