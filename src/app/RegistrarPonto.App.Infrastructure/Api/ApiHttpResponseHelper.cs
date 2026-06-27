using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Models.Api;

namespace RegistrarPonto.Infrastructure.Api;

internal static class ApiHttpResponseHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    internal static async Task<T> LerSucessoAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            var conteudo = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            if (conteudo is null)
            {
                throw new ApiIntegrationException("Resposta vazia da API.", (int)response.StatusCode);
            }

            return conteudo;
        }

        throw await CriarExcecaoAsync(response, cancellationToken);
    }

    internal static async Task GarantirSucessoAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw await CriarExcecaoAsync(response, cancellationToken);
        }
    }

    private static async Task<ApiIntegrationException> CriarExcecaoAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var statusCode = (int)response.StatusCode;
        var mensagem = $"Erro na API ({statusCode}).";

        try
        {
            var erro = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(JsonOptions, cancellationToken);
            if (!string.IsNullOrWhiteSpace(erro?.Error))
            {
                mensagem = erro.Error;
            }
        }
        catch
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                mensagem = "Sessão expirada ou credenciais inválidas.";
            }
        }

        return new ApiIntegrationException(mensagem, statusCode);
    }
}
