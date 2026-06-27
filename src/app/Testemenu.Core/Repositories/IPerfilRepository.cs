using Testemenu.Core.Entities;

namespace Testemenu.Core.Repositories;

public interface IPerfilRepository
{
    Task<Perfil> ObterAsync(CancellationToken cancellationToken = default);
}
