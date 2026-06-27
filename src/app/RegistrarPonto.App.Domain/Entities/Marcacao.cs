using RegistrarPonto.Domain.Common;
using RegistrarPonto.Domain.Enums;

namespace RegistrarPonto.Domain.Entities;

/// <summary>
/// Marcação de ponto registrada no app. O <see cref="Common.EntityBase.Id"/> é gerado no dispositivo
/// e reutilizado na API ao sincronizar o registro.
/// </summary>
public sealed class Marcacao : EntityBase
{
    public DateTime DataMarcacao { get; set; }

    public TipoMarcacao Tipo { get; set; }

    public Guid EmpregadoId { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    /// <summary>
    /// Precisão estimada do GPS no momento da marcação, em metros (não persistida).
    /// </summary>
    public double? PrecisaoLocalizacaoMetros { get; set; }

    public string Observacao { get; set; } = string.Empty;

    /// <summary>
    /// Indica se a marcação já foi confirmada pela API.
    /// </summary>
    public bool SincronizadaComApi { get; set; }
}

