using System.Data;
using Dapper;
using MySqlConnector;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Domain.Entities;
using RegistrarPonto.Api.Domain.Enums;
using RegistrarPonto.Api.Infrastructure.Repositories.Sql;

namespace RegistrarPonto.Api.Infrastructure.Repositories;

/// <summary>
/// Repositório Dapper de marcações.
/// </summary>
public sealed class MarcacaoRepository : IMarcacaoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public MarcacaoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<Marcacao?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var sql = $"""
            SELECT
                {MarcacaoSql.SelectColumns}
            FROM marcacoes
            WHERE id = @Id
            LIMIT 1;
            """;

        var registro = await connection.QuerySingleOrDefaultAsync<MarcacaoRecord>(
            new CommandDefinition(sql, new { Id = id.ToString() }, cancellationToken: cancellationToken));

        return registro is null ? null : MapearParaDominio(registro);
    }

    /// <inheritdoc />
    public async Task<List<Marcacao>> ListarAtivasPorEmpregadoAsync(
        Guid empregadoId,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var sql = $"""
            SELECT
                {MarcacaoSql.SelectColumns}
            FROM marcacoes
            WHERE empregado_id = @EmpregadoId
              AND flag_exclusao = 0
            ORDER BY data_marcacao DESC;
            """;

        var registros = await connection.QueryAsync<MarcacaoRecord>(
            new CommandDefinition(sql, new { EmpregadoId = empregadoId.ToString() }, cancellationToken: cancellationToken));

        return registros.Select(MapearParaDominio).ToList();
    }

    /// <inheritdoc />
    public async Task<Marcacao> InserirComDataServidorAsync(
        Marcacao marcacao,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sqlInsert = """
            INSERT INTO marcacoes
                (id, empregado_id, tipo, data_marcacao, latitude, longitude, observacao,
                 data_inclusao, data_exclusao, flag_exclusao)
            VALUES
                (@Id, @EmpregadoId, @Tipo, COALESCE(@DataMarcacao, NOW()), @Latitude, @Longitude, @Observacao,
                 NOW(), NULL, 0);
            """;

        try
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    sqlInsert,
                    new
                    {
                        Id = marcacao.Id.ToString(),
                        EmpregadoId = marcacao.EmpregadoId.ToString(),
                        Tipo = (int)marcacao.Tipo,
                        DataMarcacao = marcacao.DataMarcacao == default
                            ? (DateTime?)null
                            : MarcacaoDataMarcacaoHelper.Normalizar(marcacao.DataMarcacao),
                        marcacao.Latitude,
                        marcacao.Longitude,
                        marcacao.Observacao
                    },
                    cancellationToken: cancellationToken));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            // Idempotência: requisição concorrente ou reenvio gravou o mesmo id primeiro.
        }

        const string sqlSelect = """
            SELECT
                nsr             AS Nsr,
                data_marcacao   AS DataMarcacao
            FROM marcacoes
            WHERE id = @Id
            LIMIT 1;
            """;

        var registroInserido = await connection.QuerySingleAsync<MarcacaoInseridaRecord>(
            new CommandDefinition(sqlSelect, new { Id = marcacao.Id.ToString() }, cancellationToken: cancellationToken));

        marcacao.Nsr = registroInserido.Nsr;
        marcacao.DataMarcacao = registroInserido.DataMarcacao;
        return marcacao;
    }

    /// <inheritdoc />
    public async Task<Marcacao> ReativarAsync(
        Guid id,
        Guid empregadoId,
        TipoMarcacao tipo,
        double latitude,
        double longitude,
        DateTime? dataMarcacao,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sqlUpdate = """
            UPDATE marcacoes
            SET empregado_id = @EmpregadoId,
                tipo = @Tipo,
                latitude = @Latitude,
                longitude = @Longitude,
                data_marcacao = COALESCE(@DataMarcacao, NOW()),
                observacao = '',
                data_exclusao = NULL,
                flag_exclusao = 0
            WHERE id = @Id;
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(
                sqlUpdate,
                new
                {
                    Id = id.ToString(),
                    EmpregadoId = empregadoId.ToString(),
                    Tipo = (int)tipo,
                    latitude,
                    longitude,
                    DataMarcacao = dataMarcacao is null
                        ? (DateTime?)null
                        : MarcacaoDataMarcacaoHelper.Normalizar(dataMarcacao.Value)
                },
                cancellationToken: cancellationToken));

        var reativada = await ObterPorIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Marcação não encontrada após reativação.");

        return reativada;
    }

    private static Marcacao MapearParaDominio(MarcacaoRecord registro) => new()
    {
        Id = registro.Id,
        Nsr = registro.Nsr,
        EmpregadoId = registro.EmpregadoId,
        Tipo = (TipoMarcacao)registro.Tipo,
        DataMarcacao = registro.DataMarcacao,
        Latitude = registro.Latitude,
        Longitude = registro.Longitude,
        Observacao = registro.Observacao,
        DataInclusao = registro.DataInclusao,
        DataExclusao = registro.DataExclusao,
        FlagExclusao = registro.FlagExclusao
    };

    private sealed class MarcacaoRecord
    {
        public Guid Id { get; set; }
        public long Nsr { get; set; }
        public Guid EmpregadoId { get; set; }
        public int Tipo { get; set; }
        public DateTime DataMarcacao { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Observacao { get; set; } = string.Empty;
        public DateTime DataInclusao { get; set; }
        public DateTime? DataExclusao { get; set; }
        public bool FlagExclusao { get; set; }
    }

    private sealed class MarcacaoInseridaRecord
    {
        public long Nsr { get; set; }

        public DateTime DataMarcacao { get; set; }
    }
}

