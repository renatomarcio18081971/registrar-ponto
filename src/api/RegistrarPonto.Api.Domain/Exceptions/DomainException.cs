namespace RegistrarPonto.Api.Domain.Exceptions;

/// <summary>
/// Exceção base para violações de regras de negócio do domínio.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
