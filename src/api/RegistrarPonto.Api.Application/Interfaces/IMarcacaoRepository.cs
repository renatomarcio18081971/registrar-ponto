using RegistrarPonto.Api.Domain.Entities;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Persistência de marcações via Dapper.
/// </summary>
public interface IMarcacaoRepository
{
    Task<Marcacao?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Marcacao>> ListarAtivasPorEmpregadoAsync(Guid empregadoId, CancellationToken cancellationToken = default);
    Task<Marcacao> InserirComDataServidorAsync(Marcacao marcacao, CancellationToken cancellationToken = default);
}

