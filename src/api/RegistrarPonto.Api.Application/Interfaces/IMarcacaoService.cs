using RegistrarPonto.Api.Application.DTOs.Marcacoes;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Casos de uso de marcações.
/// </summary>
public interface IMarcacaoService
{
    Task<IReadOnlyList<MarcacaoDiaDto>> ListarPorCpfCnpjAsync(string cpf, string cnpj, CancellationToken cancellationToken = default);
    Task<RegistrarMarcacaoResponse> RegistrarAsync(
        RegistrarMarcacaoRequest request,
        string cpf,
        string cnpj,
        CancellationToken cancellationToken = default);
}
