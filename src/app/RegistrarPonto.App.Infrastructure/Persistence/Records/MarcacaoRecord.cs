using SQLite;

namespace RegistrarPonto.Infrastructure.Persistence.Records;

[Table("Marcacao")]
public sealed class MarcacaoRecord
{
    [PrimaryKey]
    [Column("id")]
    public string Id { get; set; } = string.Empty;

    [Column("data_marcacao")]
    public DateTime DataMarcacao { get; set; }

    [Column("longitude")]
    public double Longitude { get; set; }

    [Column("latitude")]
    public double Latitude { get; set; }

    [Column("empregado_id")]
    [Indexed]
    public string EmpregadoId { get; set; } = string.Empty;

    [Column("tipo_marcacao")]
    public int TipoMarcacao { get; set; }

    [Column("observacao")]
    public string Observacao { get; set; } = string.Empty;

    [Column("sincronizada_api")]
    public bool SincronizadaComApi { get; set; } = true;
}

