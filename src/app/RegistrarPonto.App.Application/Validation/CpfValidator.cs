namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Valida CPF brasileiro com dígitos verificadores.
/// </summary>
public static class CpfValidator
{
    /// <summary>
    /// Verifica se o CPF informado é válido (formato e dígitos verificadores).
    /// </summary>
    public static bool EhValido(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
        {
            return false;
        }

        var digitos = new string(cpf.Where(char.IsDigit).ToArray());
        if (digitos.Length != 11)
        {
            return false;
        }

        if (digitos.Distinct().Count() == 1)
        {
            return false;
        }

        var numeros = digitos.Select(c => c - '0').ToArray();

        var soma = 0;
        for (var i = 0; i < 9; i++)
        {
            soma += numeros[i] * (10 - i);
        }

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;
        if (numeros[9] != digito1)
        {
            return false;
        }

        soma = 0;
        for (var i = 0; i < 10; i++)
        {
            soma += numeros[i] * (11 - i);
        }

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;
        return numeros[10] == digito2;
    }

    /// <summary>
    /// Normaliza o CPF removendo caracteres não numéricos.
    /// </summary>
    public static string Normalizar(string cpf) =>
        new(cpf.Where(char.IsDigit).ToArray());
}
