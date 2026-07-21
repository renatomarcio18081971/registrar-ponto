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
using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Infrastructure.Api;

/// <summary>
/// Cliente HTTP dos endpoints <c>/api/Empregado/Ativar</c>, <c>RenovarToken</c> e <c>Excluir</c>.
/// </summary>
public sealed class ApiAutenticacaoService : IAutenticacaoService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _httpClient;
    private readonly IDeviceIdProvider _deviceIdProvider;
    private readonly IApiTokenStore _tokenStore;

    public ApiAutenticacaoService(
        HttpClient httpClient,
        IDeviceIdProvider deviceIdProvider,
        IApiTokenStore tokenStore,
        IOptions<ApiOptions> apiOptions)
    {
        _httpClient = httpClient;
        _deviceIdProvider = deviceIdProvider;
        _tokenStore = tokenStore;

        ApiHttpClientConfigurator.ConfigurarBaseAddress(_httpClient, apiOptions);
    }

    public async Task AtivarAsync(Empregado empregado, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(empregado);

        _tokenStore.LimparToken();

        var deviceId = ObterDeviceId(empregado);
        empregado.DeviceId = deviceId;

        var payload = new AtivarEmpregadoApiRequest
        {
            Id = empregado.Id,
            Nome = empregado.Nome,
            Cpf = empregado.Cpf,
            PisPasep = empregado.PisPasep,
            Cnpj = empregado.CnpjEmpregador,
            Latitude = empregado.Latitude,
            Longitude = empregado.Longitude,
            CercaVirtual = empregado.CercaVirtual,
            DeviceId = deviceId
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/Empregado/Ativar",
            payload,
            JsonOptions,
            cancellationToken);
        var resultado = await ApiHttpResponseHelper.LerSucessoAsync<AtivarEmpregadoApiResponse>(response, cancellationToken);

        if (string.IsNullOrWhiteSpace(resultado.Token))
        {
            throw new ApiIntegrationException("A API não retornou um token JWT.");
        }

        _tokenStore.SalvarToken(resultado.Token);
    }

    public async Task RenovarTokenAsync(Empregado empregado, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(empregado);

        var deviceId = ObterDeviceId(empregado);
        empregado.DeviceId = deviceId;

        var payload = new RenovarTokenApiRequest
        {
            Cpf = empregado.Cpf,
            Cnpj = empregado.CnpjEmpregador,
            DeviceId = deviceId
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/Empregado/RenovarToken",
            payload,
            JsonOptions,
            cancellationToken);
        var resultado = await ApiHttpResponseHelper.LerSucessoAsync<AtivarEmpregadoApiResponse>(response, cancellationToken);

        if (string.IsNullOrWhiteSpace(resultado.Token))
        {
            throw new ApiIntegrationException("A API não retornou um token JWT.");
        }

        _tokenStore.SalvarToken(resultado.Token);
    }

    public async Task ExcluirAsync(Empregado empregado, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(empregado);

        await GarantirTokenAsync(empregado, cancellationToken);

        var url =
            $"api/Empregado/Excluir?cpf={Uri.EscapeDataString(empregado.Cpf)}" +
            $"&cnpj={Uri.EscapeDataString(empregado.CnpjEmpregador)}";

        using var request = new HttpRequestMessage(HttpMethod.Delete, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenStore.ObterToken());

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await RenovarTokenAsync(empregado, cancellationToken);
            using var retryRequest = new HttpRequestMessage(HttpMethod.Delete, url);
            retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenStore.ObterToken());
            using var retryResponse = await _httpClient.SendAsync(retryRequest, cancellationToken);
            await ApiHttpResponseHelper.GarantirSucessoAsync(retryResponse, cancellationToken);
        }
        else
        {
            await ApiHttpResponseHelper.GarantirSucessoAsync(response, cancellationToken);
        }

        _tokenStore.LimparToken();
    }

    public async Task GarantirTokenAsync(Empregado empregado, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(empregado);

        try
        {
            await RenovarTokenAsync(empregado, cancellationToken);
        }
        catch (ApiIntegrationException ex) when (ex.StatusCode == (int)HttpStatusCode.Unauthorized)
        {
            await AtivarAsync(empregado, cancellationToken);
        }
    }

    private Guid ObterDeviceId(Empregado empregado) =>
        empregado.DeviceId == Guid.Empty
            ? _deviceIdProvider.ObterOuCriarDeviceId()
            : empregado.DeviceId;
}

