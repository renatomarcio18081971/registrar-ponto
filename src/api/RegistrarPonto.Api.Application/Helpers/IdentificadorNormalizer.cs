namespace RegistrarPonto.Api.Application.Helpers;

/// <summary>
/// Normalização de identificadores GUID enviados pelo app.
/// </summary>
public static class IdentificadorNormalizer
{
    public static Guid Normalizar(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new Domain.Exceptions.DomainException("Id inválido.");
        }

        return id;
    }

    public static Guid Normalizar(string id)
    {
        if (string.IsNullOrWhiteSpace(id)
            || !Guid.TryParse(id.Trim(), out var guid))
        {
            throw new Domain.Exceptions.DomainException("Id inválido.");
        }

        return Normalizar(guid);
    }
}
