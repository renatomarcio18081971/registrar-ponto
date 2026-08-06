namespace RegistrarPonto.Api.Infrastructure.Repositories.Sql;

/// <summary>
/// Fragmentos SQL reutilizados pelo repositório de marcações.
/// </summary>
internal static class MarcacaoSql
{
    internal const string SelectColumns = """
        id              AS Id,
        nsr             AS Nsr,
        empregado_id      AS EmpregadoId,
        tipo            AS Tipo,
        data_marcacao   AS DataMarcacao,
        latitude        AS Latitude,
        longitude       AS Longitude,
        observacao      AS Observacao,
        data_inclusao   AS DataInclusao,
        data_exclusao   AS DataExclusao,
        flag_exclusao   AS FlagExclusao
        """;
}
