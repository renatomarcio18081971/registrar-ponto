using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Configuration;
using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Models.Api;
using RegistrarPonto.Application.Services;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Infrastructure.Api;

/// <summary>
/// Cliente HTTP do endpoint <c>/api/Marcacao/Registrar</c>.
/// </summary>
public sealed class ApiPontoRegistroService : IPontoRegistroService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _httpClient;
    private readonly IAutenticacaoService _autenticacaoService;
    private readonly IApiTokenStore _tokenStore;

    public ApiPontoRegistroService(
        HttpClient httpClient,
        IAutenticacaoService autenticacaoService,
        IApiTokenStore tokenStore,
        IOptions<ApiOptions> apiOptions)
    {
        _httpClient = httpClient;
        _autenticacaoService = autenticacaoService;
        _tokenStore = tokenStore;

        var baseUrl = string.IsNullOrWhiteSpace(apiOptions.Value.BaseUrl)
            ? ApiUrlResolver.ObterBaseUrlPadrao()
            : apiOptions.Value.BaseUrl;

        _httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    }

    public async Task<DateTime> RegistrarAsync(
        Empregado empregado,
        Marcacao marcacao,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(empregado);
        ArgumentNullException.ThrowIfNull(marcacao);

        await _autenticacaoService.GarantirTokenAsync(empregado, cancellationToken);

        var payload = new
        {
            id = marcacao.Id,
            tipoMarcacao = (int)marcacao.Tipo,
            dataMarcacao = MarcacaoDataMarcacaoHelper.ParaEnvioApi(marcacao.DataMarcacao),
            dadosMarcacao = new
            {
                latitude = marcacao.Latitude,
                longitude = marcacao.Longitude
            }
        };

        var resultado = await EnviarRegistroAsync(payload, empregado, cancellationToken);
        return resultado.DataMarcacao;
    }

    private async Task<RegistrarMarcacaoApiResponse> EnviarRegistroAsync(
        object payload,
        Empregado empregado,
        CancellationToken cancellationToken)
    {
        using var request = CriarRequest(payload);
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _autenticacaoService.GarantirTokenAsync(empregado, cancellationToken);
            using var retryRequest = CriarRequest(payload);
            using var retryResponse = await _httpClient.SendAsync(retryRequest, cancellationToken);
            return await ApiHttpResponseHelper.LerSucessoAsync<RegistrarMarcacaoApiResponse>(
                retryResponse,
                cancellationToken);
        }

        return await ApiHttpResponseHelper.LerSucessoAsync<RegistrarMarcacaoApiResponse>(
            response,
            cancellationToken);
    }

    private HttpRequestMessage CriarRequest(object payload)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/Marcacao/Registrar")
        {
            Content = JsonContent.Create(payload, options: JsonOptions)
        };

        var token = _tokenStore.ObterToken();
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }
}

