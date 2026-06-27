using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Infrastructure.Persistence.Records;
using SQLite;

namespace RegistrarPonto.Infrastructure.Persistence;

/// <summary>
/// Gerencia a conexao SQLite (<see cref="SQLiteAsyncConnection"/>) e a criacao das tabelas.
/// O caminho do arquivo e obtido via <see cref="IDatabasePathProvider"/> (FileSystem.AppDataDirectory no MAUI).
/// </summary>
public sealed class AppDatabase : IAppDatabaseInitializer
{
    private readonly SemaphoreSlim _initializationLock = new(1, 1);
    private readonly SQLiteAsyncConnection _connection;
    private bool _initialized;

    public AppDatabase(IDatabasePathProvider databasePathProvider)
    {
        var databasePath = databasePathProvider.GetDatabasePath();
        _connection = new SQLiteAsyncConnection(
            databasePath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
    }

    public SQLiteAsyncConnection Connection => _connection;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized)
        {
            return;
        }

        await _initializationLock.WaitAsync(cancellationToken);
        try
        {
            if (_initialized)
            {
                return;
            }

            await _connection.ExecuteAsync("PRAGMA foreign_keys = ON;");
            await MigrarNomesLegadosAsync();
            await _connection.CreateTableAsync<EmpregadoRecord>();
            await _connection.CreateTableAsync<MarcacaoRecord>();
            await MigrarEmpregadoAsync();
            await MigrarMarcacaoAsync();
            await _connection.ExecuteAsync(
                """
                CREATE TRIGGER IF NOT EXISTS fk_marcacao_empregado
                BEFORE INSERT ON Marcacao
                FOR EACH ROW
                WHEN NOT EXISTS (SELECT 1 FROM Empregado WHERE id = NEW.empregado_id)
                BEGIN
                    SELECT RAISE(ABORT, 'empregado_id invalido');
                END;
                """);

            _initialized = true;
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    private async Task MigrarNomesLegadosAsync()
    {
        if (await TabelaExisteAsync("Usuario") && !await TabelaExisteAsync("Empregado"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Usuario RENAME TO Empregado;");
        }

        if (await ColunaExisteAsync("Marcacao", "usuario_id") && !await ColunaExisteAsync("Marcacao", "empregado_id"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Marcacao RENAME COLUMN usuario_id TO empregado_id;");
        }
    }

    /// <summary>
    /// Aplica migracoes incrementais na tabela Empregado (colunas adicionadas apos a versao inicial).
    /// </summary>
    private async Task MigrarEmpregadoAsync()
    {
        await AdicionarColunaSeNecessarioAsync("Empregado", "latitude", "REAL NOT NULL DEFAULT 0");
        await AdicionarColunaSeNecessarioAsync("Empregado", "longitude", "REAL NOT NULL DEFAULT 0");
        await AdicionarColunaSeNecessarioAsync("Empregado", "cerca_virtual", "INTEGER NOT NULL DEFAULT 0");
        await AdicionarColunaSeNecessarioAsync("Empregado", "device_id", "TEXT NOT NULL DEFAULT ''");
        await AdicionarColunaSeNecessarioAsync("Empregado", "modo_offline_exclusivo", "INTEGER NOT NULL DEFAULT 0");
    }

    private async Task MigrarMarcacaoAsync()
    {
        await AdicionarColunaSeNecessarioAsync("Marcacao", "sincronizada_api", "INTEGER NOT NULL DEFAULT 1");
    }

    private async Task<bool> TabelaExisteAsync(string tabela)
    {
        var result = await _connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM sqlite_master WHERE type = 'table' AND name = ?;",
            tabela);

        return result > 0;
    }

    private async Task<bool> ColunaExisteAsync(string tabela, string coluna)
    {
        var colunas = await _connection.QueryAsync<ColunaInfo>($"PRAGMA table_info({tabela});");
        return colunas.Any(c => string.Equals(c.Name, coluna, StringComparison.OrdinalIgnoreCase));
    }

    private async Task AdicionarColunaSeNecessarioAsync(string tabela, string coluna, string definicao)
    {
        if (await ColunaExisteAsync(tabela, coluna))
        {
            return;
        }

        await _connection.ExecuteAsync($"ALTER TABLE {tabela} ADD COLUMN {coluna} {definicao};");
    }

    private sealed class ColunaInfo
    {
        public string Name { get; set; } = string.Empty;
    }
}
