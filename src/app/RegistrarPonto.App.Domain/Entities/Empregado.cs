using RegistrarPonto.Domain.Common;

namespace RegistrarPonto.Domain.Entities;

/// <summary>
/// Usuário cadastrado no app. O <see cref="Common.EntityBase.Id"/> é gerado no dispositivo
/// e reutilizado na API ao ativar/sincronizar o perfil.
/// </summary>
public sealed class Empregado : EntityBase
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
    /// Identificador único do dispositivo onde o aplicativo foi instalado e configurado.
    /// Gerado automaticamente ao salvar o perfil; não é exibido na interface.
    /// </summary>
    public Guid DeviceId { get; set; }

    /// <summary>
    /// Quando true, o app não comunica com a API (perfil, marcações e sincronização ficam locais).
    /// </summary>
    public bool ModoOfflineExclusivo { get; set; }
}

