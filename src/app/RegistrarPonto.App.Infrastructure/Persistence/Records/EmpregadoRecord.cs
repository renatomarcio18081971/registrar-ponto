using SQLite;

namespace RegistrarPonto.Infrastructure.Persistence.Records;

[Table("Empregado")]
public sealed class EmpregadoRecord
{
    [PrimaryKey]
    [Column("id")]
    public string Id { get; set; } = string.Empty;

    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Column("cpf")]
    public string Cpf { get; set; } = string.Empty;

    [Column("pis_pasep")]
    public string PisPasep { get; set; } = string.Empty;

    [Column("cnpj_empregador")]
    public string CnpjEmpregador { get; set; } = string.Empty;

    [Column("data_cadastro")]
    public DateTime DataCadastro { get; set; }

    [Column("latitude")]
    public double Latitude { get; set; }

    [Column("longitude")]
    public double Longitude { get; set; }

    [Column("cerca_virtual")]
    public int CercaVirtual { get; set; }

    [Column("device_id")]
    public string DeviceId { get; set; } = string.Empty;

    [Column("modo_offline_exclusivo")]
    public bool ModoOfflineExclusivo { get; set; }
}

