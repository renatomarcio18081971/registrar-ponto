using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Helpers;

/// <summary>
/// Valida e normaliza documentos (CPF/CNPJ) usados nas regras de negócio da API.
/// </summary>
public static class DocumentoValidator
{
    public static string NormalizarCpf(string cpf)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(cpf);
        if (digitos.Length != 11)
        {
            throw new DomainException("CPF inválido.");
        }

        return digitos;
    }

    public static string NormalizarCnpj(string cnpj)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(cnpj);
        if (digitos.Length != 14)
        {
            throw new DomainException("CNPJ inválido.");
        }

        return digitos;
    }

    /// <summary>
    /// Normaliza o documento do empregador aceitando CPF (11) ou CNPJ (14).
    /// </summary>
    public static string NormalizarDocumentoEmpregador(string documento)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(documento);
        if (digitos.Length is not (11 or 14))
        {
            throw new DomainException("CPF/CNPJ inválido.");
        }

        return digitos;
    }
}
