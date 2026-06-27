namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Garante identificadores GUID válidos para entidades sincronizadas com a API.
/// </summary>
public static class IdentificadorValidator
{
    /// <summary>
    /// Atribui um novo GUID quando o identificador ainda não foi definido.
    /// </summary>
    public static Guid GarantirId(Guid id) =>
        id == Guid.Empty ? Guid.NewGuid() : id;

    /// <summary>
    /// Valida que o identificador foi informado antes de persistir ou sincronizar.
    /// </summary>
    public static void ValidarIdInformado(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Identificador é obrigatório.", nameof(id));
        }
    }
}
