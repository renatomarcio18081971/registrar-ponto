using Microsoft.Extensions.Options;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Configuration;

namespace RegistrarPonto.Infrastructure.Api;

public sealed class DefaultApiHttpMessageHandlerFactory(IOptions<ApiOptions> apiOptions)
    : IApiHttpMessageHandlerFactory
{
    public HttpMessageHandler Create()
    {
        var hostApi = ApiLocalSslPolicy.ObterHostApiEsperado(apiOptions.Value.BaseUrl);
        return new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = ApiLocalSslPolicy.CriarCallback(hostApi)
        };
    }
}
