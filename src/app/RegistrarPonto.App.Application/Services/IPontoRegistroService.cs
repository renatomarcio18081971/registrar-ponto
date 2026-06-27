using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Services;

/// <summary>
/// Integração com o registro de marcações de ponto na API.
/// </summary>
public interface IPontoRegistroService
{
    Task<DateTime> RegistrarAsync(
        Empregado empregado,
        Marcacao marcacao,
        CancellationToken cancellationToken = default);
}

