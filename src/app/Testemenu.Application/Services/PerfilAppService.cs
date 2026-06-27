using Testemenu.Core.Repositories;

namespace Testemenu.Application.Services;

public sealed class PerfilAppService(IPerfilRepository perfilRepository) : IPerfilAppService
{
    public async Task<string> ObterTextoTelaAsync(CancellationToken cancellationToken = default)
    {
        var perfil = await perfilRepository.ObterAsync(cancellationToken);
        return perfil.TextoTela;
    }
}
