using System.Net;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Middleware;

/// <summary>
/// Converte exceções de domínio em respostas HTTP padronizadas.
/// </summary>
public sealed class DomainExceptionMiddleware
{
    private static readonly IReadOnlyDictionary<Type, HttpStatusCode> StatusPorExcecao = new Dictionary<Type, HttpStatusCode>
    {
        [typeof(EmpregadoNaoEncontradoException)] = HttpStatusCode.NotFound,
        [typeof(EmpregadoJaCadastradoException)] = HttpStatusCode.Conflict,
        [typeof(IdentificadorConflitanteException)] = HttpStatusCode.Conflict,
        [typeof(CredenciaisInvalidasException)] = HttpStatusCode.Unauthorized,
        [typeof(DomainException)] = HttpStatusCode.BadRequest
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<DomainExceptionMiddleware> _logger;

    public DomainExceptionMiddleware(RequestDelegate next, ILogger<DomainExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) when (TentarObterStatus(ex, out var statusCode))
        {
            _logger.LogWarning(ex, "Exceção de domínio tratada: {Tipo}", ex.GetType().Name);
            await EscreverErroAsync(context, statusCode, ex.Message);
        }
    }

    private static bool TentarObterStatus(Exception ex, out HttpStatusCode statusCode)
    {
        var tipo = ex.GetType();
        if (StatusPorExcecao.TryGetValue(tipo, out statusCode))
        {
            return true;
        }

        if (ex is DomainException)
        {
            statusCode = HttpStatusCode.BadRequest;
            return true;
        }

        statusCode = default;
        return false;
    }

    private static async Task EscreverErroAsync(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = message });
    }
}
