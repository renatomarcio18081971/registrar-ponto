namespace RegistrarPonto.Application.Abstractions;

/// <summary>
/// Garante que o empregado local esteja registrado e autenticado na API.
/// </summary>
public interface IEmpregadoApiSincronizacaoService
{
    Task GarantirEmpregadoNaApiAsync(CancellationToken cancellationToken = default);
}
