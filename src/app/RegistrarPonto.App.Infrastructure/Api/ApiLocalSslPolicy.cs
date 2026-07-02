using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace RegistrarPonto.Infrastructure.Api;

/// <summary>
/// Aceita certificado autoassinado da API local (HTTPS em LAN). Produção com CA pública continua validando normalmente.
/// </summary>
internal static class ApiLocalSslPolicy
{
    internal static bool ValidarCertificado(
        HttpRequestMessage request,
        X509Certificate2? certificate,
        X509Chain? chain,
        SslPolicyErrors errors)
    {
        if (errors == SslPolicyErrors.None)
        {
            return true;
        }

        var host = request.RequestUri?.Host;
        return host is not null && ApiUrlResolver.EhHostApiLocal(host);
    }
}
