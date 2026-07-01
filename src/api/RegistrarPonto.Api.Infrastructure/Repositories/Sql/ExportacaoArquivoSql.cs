namespace RegistrarPonto.Api.Infrastructure.Repositories.Sql;

/// <summary>
/// Consultas SQL parametrizadas para exportação AFD.
/// </summary>
internal static class ExportacaoArquivoSql
{
    internal const string ObterEmpregadorParaAfd = """
        SELECT
            e.nsr           AS Nsr,
            e.cnpj          AS Cnpj,
            e.razao_social  AS RazaoSocial
        FROM empregador e
        WHERE REPLACE(REPLACE(REPLACE(REPLACE(e.cnpj, '.', ''), '/', ''), '-', ''), ' ', '') = @Cnpj
        ORDER BY e.data_inclusao DESC
        LIMIT 1;
        """;

    internal const string ListarMarcacoesParaAfd = """
        SELECT
            m.nsr              AS Nsr,
            m.data_marcacao    AS DataMarcacao,
            m.tipo             AS Tipo,
            u.cpf              AS Cpf,
            u.pis_pasep        AS PisPasep,
            emp.cnpj           AS CnpjEmpregador,
            emp.razao_social   AS RazaoSocialEmpregador
        FROM marcacoes m
        INNER JOIN empregados u ON u.id = m.empregado_id
        INNER JOIN empregador emp ON REPLACE(REPLACE(REPLACE(REPLACE(emp.cnpj, '.', ''), '/', ''), '-', ''), ' ', '') = @Cnpj
        WHERE u.cpf = @Cpf
          AND REPLACE(REPLACE(REPLACE(REPLACE(u.cnpj_empregador, '.', ''), '/', ''), '-', ''), ' ', '') = @Cnpj
          AND u.flag_exclusao = 0
          AND m.flag_exclusao = 0
          AND m.data_marcacao >= @DataInicial
          AND m.data_marcacao < @DataFinalExclusiva
        ORDER BY m.nsr ASC;
        """;
}
