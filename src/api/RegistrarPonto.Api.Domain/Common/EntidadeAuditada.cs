namespace RegistrarPonto.Api.Domain.Common;

/// <summary>
/// Campos de auditoria persistidos nas tabelas da API (data_inclusao, data_exclusao, flag_exclusao).
/// </summary>
public abstract class EntidadeAuditada : EntityBase
{
    public DateTime DataInclusao { get; set; }

    public DateTime? DataExclusao { get; set; }

    public bool FlagExclusao { get; set; }
}
