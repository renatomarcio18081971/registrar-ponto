using RegistrarPonto.Api.Domain.Common;
using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Domain.Entities;

/// <summary>
/// Marcação de ponto persistida na API, alinhada ao modelo do app mobile com campos de auditoria.
/// </summary>
public sealed class Marcacao : EntidadeAuditada
{
    /// <summary>
    /// Número Sequencial de Registro (AFD), gerado pelo banco de dados.
    /// </summary>
    public long Nsr { get; set; }

    public DateTime DataMarcacao { get; set; }

    public TipoMarcacao Tipo { get; set; }

    public Guid EmpregadoId { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string Observacao { get; set; } = string.Empty;
}

