namespace RegistrarPonto.Api.Domain.Exceptions;

/// <summary>
/// Lançada quando CPF, CNPJ e DeviceId não correspondem a um empregado ativo na base.
/// </summary>
public sealed class CredenciaisInvalidasException : DomainException
{
    public CredenciaisInvalidasException()
        : base("Credenciais inválidas ou empregado inativo.")
    {
    }
}

