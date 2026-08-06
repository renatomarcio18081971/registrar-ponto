namespace RegistrarPonto.Api.Application.Helpers;

/// <summary>
/// Compara coordenadas geográficas com tolerância numérica (equivalente a ~10 cm em 6 casas decimais).
/// </summary>
public static class CoordenadaComparacaoHelper
{
    private const double ToleranciaGraus = 1e-6;

    public static bool SaoEquivalentes(double valorA, double valorB) =>
        Math.Abs(valorA - valorB) < ToleranciaGraus;
}
