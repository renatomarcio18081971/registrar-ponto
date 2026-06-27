using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Repositories;

/// <summary>
/// Contrato de persistência para a entidade <see cref="Empregado"/>.
/// </summary>
public interface IEmpregadoRepository
{
    /// <summary>Insere um novo empregado no banco SQLite.</summary>
    Task AdicionarAsync(Empregado empregado);

    /// <summary>Atualiza os dados de um empregado existente.</summary>
    Task AtualizarAsync(Empregado empregado);

    /// <summary>Remove um empregado pelo identificador.</summary>
    Task RemoverAsync(Guid id);

    /// <summary>Busca um empregado pelo identificador.</summary>
    Task<Empregado?> ObterPorIdAsync(Guid id);

    /// <summary>Retorna todos os empregados cadastrados.</summary>
    Task<IEnumerable<Empregado>> ListarTodosAsync();
}

