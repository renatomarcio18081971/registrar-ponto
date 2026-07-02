namespace RegistrarPonto.Infrastructure.Api;

internal static class ApiUrlResolver
{
    internal static string ObterBaseUrlPadrao() =>
        "https://192.168.18.70";

    internal static bool EhHostApiLocal(string host) =>
        host.Equals("192.168.18.70", StringComparison.OrdinalIgnoreCase)
        || host.StartsWith("192.168.", StringComparison.Ordinal)
        || host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
        || host.Equals("127.0.0.1", StringComparison.Ordinal);
}
