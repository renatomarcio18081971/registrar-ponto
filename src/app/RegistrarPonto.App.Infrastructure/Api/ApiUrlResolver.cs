namespace RegistrarPonto.Infrastructure.Api;

internal static class ApiUrlResolver
{
    internal const string HostPadrao = "129.121.32.87";

    internal static string ObterBaseUrlPadrao() =>
        $"https://{HostPadrao}";

    internal static string ObterHostDaBaseUrl(string? baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return HostPadrao;
        }

        return Uri.TryCreate(baseUrl.TrimEnd('/'), UriKind.Absolute, out var uri)
            ? uri.Host
            : HostPadrao;
    }

    internal static bool EhHostApiComCertificadoNaoConfiavel(string host) =>
        host.Equals(HostPadrao, StringComparison.OrdinalIgnoreCase)
        || host.StartsWith("192.168.", StringComparison.Ordinal)
        || host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
        || host.Equals("127.0.0.1", StringComparison.Ordinal);
}
