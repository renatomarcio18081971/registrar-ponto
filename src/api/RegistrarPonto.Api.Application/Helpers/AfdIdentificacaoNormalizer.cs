using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Helpers;

/// <summary>
/// Normaliza identificadores do trabalhador e do empregador para o layout AFD (posição fixa).
/// </summary>
public static class AfdIdentificacaoNormalizer
{
    public static string NormalizarPisTrabalhador(string? pisPasep)
    {
        var pis = DocumentoNormalizer.SomenteDigitos(pisPasep ?? string.Empty);
        if (pis.Length > 11)
        {
            throw new DomainException(
                "PIS/PASEP do trabalhador é inválido para exportação AFD. O campo deve conter no máximo 11 dígitos.");
        }

        if (pis.Length == 0 || pis.All(c => c == '0'))
        {
            throw new DomainException(
                "PIS/PASEP do trabalhador é obrigatório para exportação AFD. Informe 11 dígitos numéricos.");
        }

        return pis.PadLeft(11, '0');
    }

    public static string NormalizarCnpjEmpregador(string? cnpj)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(cnpj ?? string.Empty);
        if (digitos.Length != 14)
        {
            throw new DomainException(
                "CNPJ do empregador é inválido para exportação AFD. Informe 14 dígitos numéricos.");
        }

        return digitos;
    }
}
