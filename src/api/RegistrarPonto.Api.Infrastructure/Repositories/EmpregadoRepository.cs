using System.Data;
using Dapper;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Domain.Entities;

namespace RegistrarPonto.Api.Infrastructure.Repositories;

/// <summary>
/// Repositório Dapper de empregados.
/// </summary>
public sealed class EmpregadoRepository : IEmpregadoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public EmpregadoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<Empregado?> ObterPorIdAsync(
        Guid id,
        bool incluirExcluidos = false,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var sql = """
            SELECT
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
            FROM empregados
            WHERE id = @Id
            """;

        if (!incluirExcluidos)
        {
            sql += " AND flag_exclusao = 0";
        }

        sql += " LIMIT 1;";

        return await connection.QuerySingleOrDefaultAsync<Empregado>(
            new CommandDefinition(sql, new { Id = id.ToString() }, cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Empregado?> ObterPorCpfCnpjAsync(
        string cpf,
        string cnpj,
        bool incluirExcluidos = false,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var sql = """
            SELECT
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
            FROM empregados
            WHERE cpf = @Cpf
              AND cnpj_empregador = @Cnpj
            """;

        if (!incluirExcluidos)
        {
            sql += " AND flag_exclusao = 0";
        }

        sql += " LIMIT 1;";

        return await connection.QuerySingleOrDefaultAsync<Empregado>(
            new CommandDefinition(sql, new { Cpf = cpf, Cnpj = cnpj }, cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Empregado?> ObterAtivoPorCredenciaisAsync(
        string cpf,
        string cnpj,
        Guid deviceId,
        CancellationToken cancellationToken = default)
    {
        cpf = DocumentoNormalizer.SomenteDigitos(cpf);
        cnpj = DocumentoNormalizer.SomenteDigitos(cnpj);

        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT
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
            FROM empregados
            WHERE cpf = @Cpf
              AND cnpj_empregador = @Cnpj
              AND LOWER(device_id) = LOWER(@DeviceId)
              AND flag_exclusao = 0
            LIMIT 1;
            """;

        return await connection.QuerySingleOrDefaultAsync<Empregado>(
            new CommandDefinition(
                sql,
                new { Cpf = cpf, Cnpj = cnpj, DeviceId = deviceId.ToString() },
                cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Empregado>> ListarAtivosPorCnpjAsync(
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT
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
            FROM empregados
            WHERE cnpj_empregador = @Cnpj
              AND flag_exclusao = 0
            ORDER BY nome;
            """;

        var empregados = await connection.QueryAsync<Empregado>(
            new CommandDefinition(sql, new { Cnpj = cnpj }, cancellationToken: cancellationToken));

        return empregados.ToList();
    }

    /// <inheritdoc />
    public async Task InserirAsync(Empregado empregado, CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            INSERT INTO empregados
                (id, nome, cpf, pis_pasep, cnpj_empregador, data_cadastro, latitude, longitude,
                 cerca_virtual, device_id, data_inclusao, data_exclusao, flag_exclusao)
            VALUES
                (@Id, @Nome, @Cpf, @PisPasep, @CnpjEmpregador, @DataCadastro, @Latitude, @Longitude,
                 @CercaVirtual, @DeviceId, @DataInclusao, @DataExclusao, @FlagExclusao);
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(sql, MapearParametros(empregado), cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task AtualizarAsync(Empregado empregado, CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            UPDATE empregados
            SET nome = @Nome,
                cpf = @Cpf,
                pis_pasep = @PisPasep,
                cnpj_empregador = @CnpjEmpregador,
                data_cadastro = @DataCadastro,
                latitude = @Latitude,
                longitude = @Longitude,
                cerca_virtual = @CercaVirtual,
                device_id = @DeviceId,
                data_inclusao = @DataInclusao,
                data_exclusao = @DataExclusao,
                flag_exclusao = @FlagExclusao
            WHERE id = @Id;
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(sql, MapearParametros(empregado), cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task ExcluirLogicamenteAsync(
        Guid id,
        DateTime dataExclusao,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            UPDATE empregados
            SET flag_exclusao = 1,
                data_exclusao = @DataExclusao
            WHERE id = @Id;
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(sql, new { Id = id.ToString(), DataExclusao = dataExclusao }, cancellationToken: cancellationToken));
    }

    private static object MapearParametros(Empregado empregado) => new
    {
        Id = empregado.Id.ToString(),
        empregado.Nome,
        empregado.Cpf,
        empregado.PisPasep,
        CnpjEmpregador = empregado.CnpjEmpregador,
        empregado.DataCadastro,
        empregado.Latitude,
        empregado.Longitude,
        CercaVirtual = empregado.CercaVirtual,
        DeviceId = empregado.DeviceId.ToString(),
        empregado.DataInclusao,
        empregado.DataExclusao,
        FlagExclusao = empregado.FlagExclusao ? 1 : 0
    };
}

