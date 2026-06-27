namespace RegistrarPonto.Application.Services;

/// <summary>
/// Envia marcações pendentes (offline) para a API.
/// </summary>
public interface IMarcacaoSincronizacaoService
{
    Task<int> SincronizarPendentesAsync(CancellationToken cancellationToken = default);
}
