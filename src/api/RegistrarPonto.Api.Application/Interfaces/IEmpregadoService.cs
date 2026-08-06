using RegistrarPonto.Api.Application.DTOs.Empregados;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Casos de uso de empregados.
/// </summary>
public interface IEmpregadoService
{
    Task<AtivarEmpregadoResponse> AtivarAsync(
        AtivarEmpregadoRequest request,
        CancellationToken cancellationToken = default);

    Task<RenovarTokenResponse> RenovarTokenAsync(
        RenovarTokenRequest request,
        CancellationToken cancellationToken = default);

    Task<List<EmpregadoResumoDto>> ListarPorCnpjAsync(string cnpj, CancellationToken cancellationToken = default);

    Task ExcluirLogicamenteAsync(string cnpj, string cpf, CancellationToken cancellationToken = default);
}
