using Testemenu.Core.Entities;
using Testemenu.Core.Repositories;

namespace Testemenu.Infrastructure.Persistence;

public sealed class InMemoryPerfilRepository : IPerfilRepository
{
    public Task<Perfil> ObterAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new Perfil(Perfil.TextoTelaPadrao));
    }
}
