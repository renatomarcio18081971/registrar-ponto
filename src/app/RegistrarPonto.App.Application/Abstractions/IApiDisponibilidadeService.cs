namespace RegistrarPonto.Application.Abstractions;

/// <summary>
/// Verifica se a API está acessível antes de operações que exigem integração online.
/// </summary>
public interface IApiDisponibilidadeService
{
    Task GarantirApiAcessivelAsync(CancellationToken cancellationToken = default);
}
