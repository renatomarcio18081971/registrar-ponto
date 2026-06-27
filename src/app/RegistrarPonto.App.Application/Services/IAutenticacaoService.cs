using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Services;

/// <summary>
/// Integração com os endpoints de autenticação e gestão de empregado na API.
/// </summary>
public interface IAutenticacaoService
{
    Task AtivarAsync(Empregado empregado, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Empregado empregado, CancellationToken cancellationToken = default);
    Task RenovarTokenAsync(Empregado empregado, CancellationToken cancellationToken = default);

    /// <summary>
    /// Garante um token JWT válido e alinhado ao CPF/CNPJ/DeviceId do empregado local.
    /// </summary>
    Task GarantirTokenAsync(Empregado empregado, CancellationToken cancellationToken = default);
}

