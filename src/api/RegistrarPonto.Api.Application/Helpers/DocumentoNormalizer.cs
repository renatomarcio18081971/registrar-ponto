namespace RegistrarPonto.Api.Application.Helpers;

/// <summary>
/// Normaliza documentos removendo formatação.
/// </summary>
public static class DocumentoNormalizer
{
    public static string SomenteDigitos(string valor) =>
        new string(valor.Where(char.IsDigit).ToArray());
}
