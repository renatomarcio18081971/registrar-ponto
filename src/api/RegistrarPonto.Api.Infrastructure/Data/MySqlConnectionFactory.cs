using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using RegistrarPonto.Api.Application.Interfaces;

namespace RegistrarPonto.Api.Infrastructure.Data;

/// <summary>
/// Cria conexões abertas com o MySQL usando a connection string configurada.
/// </summary>
public sealed class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public MySqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não foi configurada.");
    }

    /// <inheritdoc />
    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
