namespace RegistrarPonto.Api.Domain.Exceptions;

/// <summary>
/// Lançada quando o empregado não é encontrado para os documentos informados.
/// </summary>
public sealed class EmpregadoNaoEncontradoException : DomainException
{
    public EmpregadoNaoEncontradoException(string cpf, string cnpj)
        : base($"Usuário com CPF '{cpf}' e CNPJ '{cnpj}' não foi encontrado.")
    {
    }
}

