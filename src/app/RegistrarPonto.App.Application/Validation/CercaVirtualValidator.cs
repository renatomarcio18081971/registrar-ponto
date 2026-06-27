using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Valida se a localização atual está dentro da cerca virtual configurada no perfil do empregado.
/// </summary>
public static class CercaVirtualValidator
{
    /// <summary>
    /// Mensagem exibida quando a localização atual está fora do raio permitido.
    /// </summary>
    public const string MensagemForaDosLimites =
        "Você não está nos limites permitidos para bater ponto.";

    private const double RaioTerraMetros = 6_371_000d;

    /// <summary>
    /// Verifica se o empregado possui cerca virtual ativa (coordenadas e raio configurados).
    /// </summary>
    public static bool CercaConfigurada(Empregado empregado) =>
        empregado.CercaVirtual > 0
        && (empregado.Latitude != 0 || empregado.Longitude != 0);

    /// <summary>
    /// Indica se a coordenada informada está dentro do raio da cerca virtual do empregado.
    /// Quando a cerca não está configurada, a validação é considerada aprovada.
    /// </summary>
    public static bool EstaDentroDaCerca(Empregado empregado, double latitudeAtual, double longitudeAtual)
    {
        if (!CercaConfigurada(empregado))
        {
            return true;
        }

        if (latitudeAtual == 0 && longitudeAtual == 0)
        {
            return false;
        }

        var distanciaMetros = CalcularDistanciaMetros(
            empregado.Latitude,
            empregado.Longitude,
            latitudeAtual,
            longitudeAtual);

        return distanciaMetros <= empregado.CercaVirtual;
    }

    /// <summary>
    /// Calcula a distância em metros entre duas coordenadas geográficas usando a fórmula de Haversine.
    /// </summary>
    public static double CalcularDistanciaMetros(
        double latitudeOrigem,
        double longitudeOrigem,
        double latitudeDestino,
        double longitudeDestino)
    {
        var latitudeOrigemRad = GrausParaRadianos(latitudeOrigem);
        var latitudeDestinoRad = GrausParaRadianos(latitudeDestino);
        var deltaLatitude = GrausParaRadianos(latitudeDestino - latitudeOrigem);
        var deltaLongitude = GrausParaRadianos(longitudeDestino - longitudeOrigem);

        var a = Math.Sin(deltaLatitude / 2) * Math.Sin(deltaLatitude / 2)
                + Math.Cos(latitudeOrigemRad) * Math.Cos(latitudeDestinoRad)
                * Math.Sin(deltaLongitude / 2) * Math.Sin(deltaLongitude / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return RaioTerraMetros * c;
    }

    private static double GrausParaRadianos(double graus) =>
        graus * Math.PI / 180d;
}

