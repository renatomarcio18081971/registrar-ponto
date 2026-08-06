using RegistrarPonto.Api.Domain.Entities;

using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Persistência de marcações via Dapper.
/// </summary>
public interface IMarcacaoRepository
{
    Task<Marcacao?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Marcacao>> ListarAtivasPorEmpregadoAsync(Guid empregadoId, CancellationToken cancellationToken = default);
    Task<Marcacao> InserirComDataServidorAsync(Marcacao marcacao, CancellationToken cancellationToken = default);
    Task<Marcacao> ReativarAsync(
        Guid id,
        Guid empregadoId,
        TipoMarcacao tipo,
        double latitude,
        double longitude,
        DateTime? dataMarcacao,
        CancellationToken cancellationToken = default);
}

