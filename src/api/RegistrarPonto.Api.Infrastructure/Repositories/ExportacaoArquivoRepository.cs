using Dapper;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Application.Models.Exportacao;
using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Infrastructure.Repositories;

/// <summary>
/// Consultas Dapper para exportação de arquivos.
/// </summary>
public sealed class ExportacaoArquivoRepository : IExportacaoArquivoRepository
{
    private const string FiltroCnpjNormalizado = """
        REPLACE(REPLACE(REPLACE(REPLACE({0}, '.', ''), '/', ''), '-', ''), ' ', '') = @Cnpj
        """;

    private readonly IDbConnectionFactory _connectionFactory;

    public ExportacaoArquivoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<EmpregadorAfdConsulta?> ObterEmpregadorParaAfdAsync(
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        cnpj = DocumentoNormalizer.SomenteDigitos(cnpj);

        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var sql = $"""
            SELECT
                e.nsr           AS Nsr,
                e.cnpj          AS Cnpj,
                e.razao_social  AS RazaoSocial
            FROM empregador e
            WHERE {string.Format(FiltroCnpjNormalizado, "e.cnpj")}
            ORDER BY e.data_inclusao DESC
            LIMIT 1;
            """;

        return await connection.QueryFirstOrDefaultAsync<EmpregadorAfdConsulta>(
            new CommandDefinition(sql, new { Cnpj = cnpj }, cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MarcacaoAfdConsulta>> ListarMarcacoesParaAfdAsync(
        string cpf,
        string cnpj,
        DateTime dataInicial,
        DateTime dataFinal,
        CancellationToken cancellationToken = default)
    {
        cpf = DocumentoNormalizer.SomenteDigitos(cpf);
        cnpj = DocumentoNormalizer.SomenteDigitos(cnpj);

        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var filtroCnpjEmpregado = string.Format(FiltroCnpjNormalizado, "u.cnpj_empregador");
        var filtroCnpjEmpregador = string.Format(FiltroCnpjNormalizado, "emp.cnpj");

        var sql = $"""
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
            INNER JOIN empregador emp ON {filtroCnpjEmpregador}
            WHERE u.cpf = @Cpf
              AND {filtroCnpjEmpregado}
              AND u.flag_exclusao = 0
              AND m.flag_exclusao = 0
              AND m.data_marcacao >= @DataInicial
              AND m.data_marcacao < @DataFinalExclusiva
            ORDER BY m.nsr ASC;
            """;

        var registros = await connection.QueryAsync<MarcacaoAfdConsultaRecord>(
            new CommandDefinition(
                sql,
                new
                {
                    Cpf = cpf,
                    Cnpj = cnpj,
                    DataInicial = dataInicial.Date,
                    DataFinalExclusiva = dataFinal.Date.AddDays(1)
                },
                cancellationToken: cancellationToken));

        return registros
            .Select(r => new MarcacaoAfdConsulta
            {
                Nsr = r.Nsr,
                DataMarcacao = r.DataMarcacao,
                Tipo = (TipoMarcacao)r.Tipo,
                Cpf = r.Cpf,
                PisPasep = r.PisPasep,
                CnpjEmpregador = r.CnpjEmpregador,
                RazaoSocialEmpregador = r.RazaoSocialEmpregador
            })
            .ToList();
    }

    private sealed class MarcacaoAfdConsultaRecord
    {
        public long Nsr { get; init; }

        public DateTime DataMarcacao { get; init; }

        public int Tipo { get; init; }

        public string Cpf { get; init; } = string.Empty;

        public string PisPasep { get; init; } = string.Empty;

        public string CnpjEmpregador { get; init; } = string.Empty;

        public string RazaoSocialEmpregador { get; init; } = string.Empty;
    }
}
