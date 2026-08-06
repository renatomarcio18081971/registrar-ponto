using System.Globalization;

namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Converte e valida coordenadas geográficas informadas no formulário.
/// </summary>
public static class CoordenadaGeograficaParser
{
    public static bool TentarParse(string? texto, out double valor)
    {
        valor = 0;
        if (string.IsNullOrWhiteSpace(texto))
        {
            return false;
        }

        var normalizado = texto.Trim().Replace(',', '.');

        return double.TryParse(
            normalizado,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out valor);
    }
}
