using System.Data;
using Dapper;
using MySqlConnector;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Domain.Entities;
using RegistrarPonto.Api.Domain.Enums;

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

        const string sql = """
            SELECT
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
            FROM marcacoes
            WHERE id = @Id
            LIMIT 1;
            """;

        var registro = await connection.QuerySingleOrDefaultAsync<MarcacaoRecord>(
            new CommandDefinition(sql, new { Id = id.ToString() }, cancellationToken: cancellationToken));

        return registro is null ? null : MapearParaDominio(registro);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Marcacao>> ListarAtivasPorEmpregadoAsync(
        Guid empregadoId,
        CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT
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
                            ? null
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

    private static Marcacao MapearParaDominio(MarcacaoRecord registro) => new()
    {
        Id = registro.Id,  // No need to parse
        Nsr = registro.Nsr,
        EmpregadoId = registro.EmpregadoId,  // No need to parse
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
        public Guid Id { get; init; }  // Changed from string
        public long Nsr { get; init; }
        public Guid EmpregadoId { get; init; }  // Changed from string
        public int Tipo { get; init; }
        public DateTime DataMarcacao { get; init; }
        public double Latitude { get; init; }
        public double Longitude { get; init; }
        public string Observacao { get; init; } = string.Empty;
        public DateTime DataInclusao { get; init; }
        public DateTime? DataExclusao { get; init; }
        public bool FlagExclusao { get; init; }
    }

    private sealed class MarcacaoInseridaRecord
    {
        public long Nsr { get; init; }

        public DateTime DataMarcacao { get; init; }
    }
}

