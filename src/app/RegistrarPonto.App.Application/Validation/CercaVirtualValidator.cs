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
    /// Margem numérica para evitar rejeição por imprecisão de ponto flutuante (metros).
    /// </summary>
    private const double MargemNumericaMetros = 1d;

    /// <summary>
    /// Limite superior da margem de imprecisão do GPS aplicada ao raio da cerca.
    /// </summary>
    private const double MargemMaximaPrecisaoGpsMetros = 50d;

    /// <summary>
    /// Verifica se o empregado possui cerca virtual ativa (coordenadas e raio configurados).
    /// </summary>
    public static bool CercaConfigurada(Empregado empregado) =>
        empregado.CercaVirtual > 0
        && CoordenadasValidas(empregado.Latitude, empregado.Longitude);

    /// <summary>
    /// Indica se a coordenada informada está dentro do raio da cerca virtual do empregado.
    /// Quando a cerca não está configurada, a validação é considerada aprovada.
    /// </summary>
    public static bool EstaDentroDaCerca(
        Empregado empregado,
        double latitudeAtual,
        double longitudeAtual,
        double? precisaoGpsMetros = null)
    {
        if (!CercaConfigurada(empregado))
        {
            return true;
        }

        if (!CoordenadasValidas(latitudeAtual, longitudeAtual))
        {
            return false;
        }

        var distanciaMetros = CalcularDistanciaMetros(
            empregado.Latitude,
            empregado.Longitude,
            latitudeAtual,
            longitudeAtual);

        var raioPermitidoMetros = empregado.CercaVirtual
            + ObterMargemPrecisaoGps(precisaoGpsMetros)
            + MargemNumericaMetros;

        return distanciaMetros <= raioPermitidoMetros;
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

    /// <summary>
    /// Indica se latitude e longitude representam um ponto geográfico válido.
    /// </summary>
    public static bool CoordenadasValidas(double latitude, double longitude)
    {
        if (double.IsNaN(latitude) || double.IsNaN(longitude)
            || double.IsInfinity(latitude) || double.IsInfinity(longitude))
        {
            return false;
        }

        if (latitude is < -90 or > 90 || longitude is < -180 or > 180)
        {
            return false;
        }

        return !(Math.Abs(latitude) < double.Epsilon && Math.Abs(longitude) < double.Epsilon);
    }

    private static double ObterMargemPrecisaoGps(double? precisaoGpsMetros) =>
        precisaoGpsMetros is > 0
            ? Math.Min(precisaoGpsMetros.Value, MargemMaximaPrecisaoGpsMetros)
            : 0;

    private static double GrausParaRadianos(double graus) =>
        graus * Math.PI / 180d;
}
