namespace Testemenu.Application.Services;

public interface IPerfilAppService
{
    Task<string> ObterTextoTelaAsync(CancellationToken cancellationToken = default);
}
