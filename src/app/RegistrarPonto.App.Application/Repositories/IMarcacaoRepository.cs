using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Repositories;

/// <summary>
/// Contrato de persistência para a entidade <see cref="Marcacao"/>.
/// </summary>
public interface IMarcacaoRepository
{
    /// <summary>Insere uma nova marcação de ponto no banco SQLite.</summary>
    Task AdicionarAsync(Marcacao marcacao);

    /// <summary>Atualiza uma marcação existente.</summary>
    Task AtualizarAsync(Marcacao marcacao);

    /// <summary>Remove uma marcação pelo identificador.</summary>
    Task RemoverAsync(Guid id);

    /// <summary>Busca uma marcação pelo identificador.</summary>
    Task<Marcacao?> ObterPorIdAsync(Guid id);

    /// <summary>Lista todas as marcações de um empregado, da mais recente para a mais antiga.</summary>
    Task<IEnumerable<Marcacao>> ListarPorEmpregadoAsync(Guid empregadoId);

    /// <summary>Retorna a marcação mais recente do empregado no dia informado.</summary>
    Task<Marcacao?> ObterUltimaMarcacaoDoDiaAsync(
        Guid empregadoId,
        DateTime dataReferencia,
        Guid marcacaoIdIgnorar = default);

    /// <summary>Lista marcações de um empregado dentro de um intervalo de datas (inclusive).</summary>
    Task<IEnumerable<Marcacao>> ListarPorEmpregadoEPeriodoAsync(Guid empregadoId, DateTime dataInicio, DateTime dataFim);

    /// <summary>Lista marcações ainda não confirmadas pela API.</summary>
    Task<IReadOnlyList<Marcacao>> ListarPendentesSincronizacaoAsync(CancellationToken cancellationToken = default);
}

