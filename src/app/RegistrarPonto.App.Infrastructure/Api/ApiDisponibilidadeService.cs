using Microsoft.Extensions.Options;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Configuration;
using RegistrarPonto.Application.Validation;

namespace RegistrarPonto.Infrastructure.Api;

/// <summary>
/// Verifica conectividade com a API via endpoint público <c>GET api/Info</c>.
/// </summary>
public sealed class ApiDisponibilidadeService : IApiDisponibilidadeService
{
    private static readonly TimeSpan TimeoutVerificacao = TimeSpan.FromSeconds(10);

    private readonly HttpClient _httpClient;
    private readonly IConectividadeService _conectividadeService;

    public ApiDisponibilidadeService(
        HttpClient httpClient,
        IConectividadeService conectividadeService,
        IOptions<ApiOptions> apiOptions)
    {
        _httpClient = httpClient;
        _conectividadeService = conectividadeService;

        var baseUrl = string.IsNullOrWhiteSpace(apiOptions.Value.BaseUrl)
            ? ApiUrlResolver.ObterBaseUrlPadrao()
            : apiOptions.Value.BaseUrl;

        _httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        _httpClient.Timeout = TimeoutVerificacao;
    }

    public async Task GarantirApiAcessivelAsync(CancellationToken cancellationToken = default)
    {
        if (!_conectividadeService.PossuiInternet())
        {
            throw PerfilSalvamentoDisponibilidade.CriarExcecaoIndisponivel();
        }

        try
        {
            using var response = await _httpClient.GetAsync("api/Info", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw PerfilSalvamentoDisponibilidade.CriarExcecaoIndisponivel();
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw PerfilSalvamentoDisponibilidade.CriarExcecaoIndisponivel();
        }
    }
}
