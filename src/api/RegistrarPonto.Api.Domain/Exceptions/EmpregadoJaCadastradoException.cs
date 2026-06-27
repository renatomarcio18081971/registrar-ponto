namespace RegistrarPonto.Api.Domain.Exceptions;

/// <summary>
/// Lançada quando já existe um empregado cadastrado para os documentos informados.
/// </summary>
public sealed class EmpregadoJaCadastradoException : DomainException
{
    public EmpregadoJaCadastradoException(string cpf, string cnpj)
        : base("Usuário já está cadastrado na base.")
    {
    }
}

