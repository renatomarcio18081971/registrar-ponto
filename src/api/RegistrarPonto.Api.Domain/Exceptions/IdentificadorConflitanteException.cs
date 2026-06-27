namespace RegistrarPonto.Api.Domain.Exceptions;

/// <summary>
/// Lançada quando o Id informado já existe na base com dados diferentes.
/// </summary>
public sealed class IdentificadorConflitanteException : DomainException
{
    public IdentificadorConflitanteException()
        : base("Id já utilizado com dados diferentes.")
    {
    }
}
