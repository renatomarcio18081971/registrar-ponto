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

        if (await ColunaExisteMarcacaoAsync("usuario_id") && !await ColunaExisteMarcacaoAsync("empregado_id"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Marcacao RENAME COLUMN usuario_id TO empregado_id;");
        }
    }

    /// <summary>
    /// Aplica migracoes incrementais na tabela Empregado (colunas adicionadas apos a versao inicial).
    /// </summary>
    private async Task MigrarEmpregadoAsync()
    {
        if (!await ColunaExisteEmpregadoAsync("latitude"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Empregado ADD COLUMN latitude REAL NOT NULL DEFAULT 0;");
        }

        if (!await ColunaExisteEmpregadoAsync("longitude"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Empregado ADD COLUMN longitude REAL NOT NULL DEFAULT 0;");
        }

        if (!await ColunaExisteEmpregadoAsync("cerca_virtual"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Empregado ADD COLUMN cerca_virtual INTEGER NOT NULL DEFAULT 0;");
        }

        if (!await ColunaExisteEmpregadoAsync("device_id"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Empregado ADD COLUMN device_id TEXT NOT NULL DEFAULT '';");
        }

        if (!await ColunaExisteEmpregadoAsync("modo_offline_exclusivo"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Empregado ADD COLUMN modo_offline_exclusivo INTEGER NOT NULL DEFAULT 0;");
        }
    }

    private async Task MigrarMarcacaoAsync()
    {
        if (!await ColunaExisteMarcacaoAsync("sincronizada_api"))
        {
            await _connection.ExecuteAsync("ALTER TABLE Marcacao ADD COLUMN sincronizada_api INTEGER NOT NULL DEFAULT 1;");
        }
    }

    private async Task<bool> TabelaExisteAsync(string tabela)
    {
        var result = await _connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM sqlite_master WHERE type = 'table' AND name = ?;",
            tabela);

        return result > 0;
    }

    private async Task<bool> ColunaExisteEmpregadoAsync(string coluna)
    {
        var colunas = await _connection.QueryAsync<ColunaInfo>("PRAGMA table_info(Empregado);");
        return colunas.Any(c => string.Equals(c.Name, coluna, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<bool> ColunaExisteMarcacaoAsync(string coluna)
    {
        var colunas = await _connection.QueryAsync<ColunaInfo>("PRAGMA table_info(Marcacao);");
        return colunas.Any(c => string.Equals(c.Name, coluna, StringComparison.OrdinalIgnoreCase));
    }

    private sealed class ColunaInfo
    {
        public string Name { get; set; } = string.Empty;
    }
}
