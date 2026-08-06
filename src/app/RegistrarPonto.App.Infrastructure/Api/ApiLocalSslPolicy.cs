using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace RegistrarPonto.Infrastructure.Api;

/// <summary>
/// Aceita certificado autoassinado só em IP legado/LAN/localhost. Domínio com CA pública (ex.: Let's Encrypt) valida normalmente.
/// </summary>
public static class ApiLocalSslPolicy
{
    public static string ObterHostApiEsperado(string? baseUrl) =>
        ApiUrlResolver.ObterHostDaBaseUrl(baseUrl);

    public static Func<HttpRequestMessage, X509Certificate2?, X509Chain?, SslPolicyErrors, bool> CriarCallback(
        string? hostApiEsperado) =>
        (request, certificate, chain, errors) =>
            ValidarCertificado(request, certificate, chain, errors, hostApiEsperado);

    public static bool ValidarCertificado(
        HttpRequestMessage request,
        X509Certificate2? certificate,
        X509Chain? chain,
        SslPolicyErrors errors,
        string? hostApiEsperado = null)
    {
        if (errors == SslPolicyErrors.None)
        {
            return true;
        }

        var host = request.RequestUri?.Host ?? hostApiEsperado;
        return !string.IsNullOrWhiteSpace(host)
            && ApiUrlResolver.EhHostApiComCertificadoNaoConfiavel(host);
    }
}
