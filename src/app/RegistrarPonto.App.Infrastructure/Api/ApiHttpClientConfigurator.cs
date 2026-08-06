using Microsoft.Extensions.Options;
using RegistrarPonto.Application.Configuration;

namespace RegistrarPonto.Infrastructure.Api;

/// <summary>
/// Configuração compartilhada de <see cref="HttpClient"/> para clientes da API.
/// </summary>
internal static class ApiHttpClientConfigurator
{
    internal static void ConfigurarBaseAddress(HttpClient httpClient, IOptions<ApiOptions> apiOptions)
    {
        var baseUrl = string.IsNullOrWhiteSpace(apiOptions.Value.BaseUrl)
            ? ApiUrlResolver.ObterBaseUrlPadrao()
            : apiOptions.Value.BaseUrl;

        httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    }
}
