using RegistrarPonto.Api.Application.DTOs.Empregados;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Casos de uso de empregados.
/// </summary>
public interface IEmpregadoService
{
    Task<AtivarEmpregadoResponse> AtivarAsync(
        string id,
        string nome,
        string cpf,
        string pisPasep,
        string cnpj,
        double latitude,
        double longitude,
        int cercaVirtual,
        string deviceId,
        Func<string, string, Guid, string> gerarToken,
        CancellationToken cancellationToken = default);
    Task<RenovarTokenResponse> RenovarTokenAsync(string cpf, string cnpj, string deviceId, Func<string, string, Guid, string> gerarToken, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmpregadoResumoDto>> ListarPorCnpjAsync(string cnpj, CancellationToken cancellationToken = default);
    Task ExcluirLogicamenteAsync(string cnpj, string cpf, CancellationToken cancellationToken = default);
}

