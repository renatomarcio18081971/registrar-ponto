using System.Data;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Factory de conexões com o banco MySQL.
/// </summary>
public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
