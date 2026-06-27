namespace RegistrarPonto.Api.Infrastructure.Repositories.Sql;

/// <summary>
/// Fragmentos SQL reutilizados pelo repositório de empregados.
/// </summary>
internal static class EmpregadoSql
{
    internal const string SelectColumns = """
        id               AS Id,
        nome             AS Nome,
        cpf              AS Cpf,
        pis_pasep        AS PisPasep,
        cnpj_empregador  AS CnpjEmpregador,
        data_cadastro    AS DataCadastro,
        latitude         AS Latitude,
        longitude        AS Longitude,
        cerca_virtual    AS CercaVirtual,
        device_id        AS DeviceId,
        data_inclusao    AS DataInclusao,
        data_exclusao    AS DataExclusao,
        flag_exclusao    AS FlagExclusao
        """;
}
