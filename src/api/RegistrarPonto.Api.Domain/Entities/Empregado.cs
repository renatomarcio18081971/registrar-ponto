using RegistrarPonto.Api.Domain.Common;

namespace RegistrarPonto.Api.Domain.Entities;

/// <summary>
/// Usuário persistido na API, alinhado ao modelo do app mobile com campos de auditoria.
/// </summary>
public sealed class Empregado : EntidadeAuditada
{
    public string Nome { get; set; } = string.Empty;

    public string Cpf { get; set; } = string.Empty;

    public string PisPasep { get; set; } = string.Empty;

    public string CnpjEmpregador { get; set; } = string.Empty;

    public DateTime DataCadastro { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    /// <summary>
    /// Raio em metros da cerca virtual em torno de <see cref="Latitude"/> e <see cref="Longitude"/>.
    /// </summary>
    public int CercaVirtual { get; set; }

    /// <summary>
    /// Identificador do dispositivo móvel que originou o cadastro/sincronização.
    /// </summary>
    public Guid DeviceId { get; set; }
}

