using RegistrarPonto.Api.Domain.Entities;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Persistência de empregados via Dapper.
/// </summary>
public interface IEmpregadoRepository
{
    Task<Empregado?> ObterPorIdAsync(Guid id, bool incluirExcluidos = false, CancellationToken cancellationToken = default);
    Task<Empregado?> ObterPorCpfCnpjAsync(string cpf, string cnpj, bool incluirExcluidos = false, CancellationToken cancellationToken = default);
    Task<Empregado?> ObterAtivoPorCredenciaisAsync(string cpf, string cnpj, Guid deviceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Empregado>> ListarAtivosPorCnpjAsync(string cnpj, CancellationToken cancellationToken = default);
    Task InserirAsync(Empregado empregado, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Empregado empregado, CancellationToken cancellationToken = default);
    Task ExcluirLogicamenteAsync(Guid id, DateTime dataExclusao, CancellationToken cancellationToken = default);
}

