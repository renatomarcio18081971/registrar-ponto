using System.Net;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Middleware;

/// <summary>
/// Converte exceções de domínio em respostas HTTP padronizadas.
/// </summary>
public sealed class DomainExceptionMiddleware
{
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
        catch (EmpregadoNaoEncontradoException ex)
        {
            _logger.LogWarning(ex, "Usuário não encontrado");
            await EscreverErroAsync(context, HttpStatusCode.NotFound, ex.Message);
        }
        catch (EmpregadoJaCadastradoException ex)
        {
            _logger.LogWarning(ex, "Usuário já cadastrado");
            await EscreverErroAsync(context, HttpStatusCode.Conflict, ex.Message);
        }
        catch (IdentificadorConflitanteException ex)
        {
            _logger.LogWarning(ex, "Id conflitante");
            await EscreverErroAsync(context, HttpStatusCode.Conflict, ex.Message);
        }
        catch (CredenciaisInvalidasException ex)
        {
            _logger.LogWarning(ex, "Credenciais inválidas");
            await EscreverErroAsync(context, HttpStatusCode.Unauthorized, ex.Message);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Violação de regra de negócio");
            await EscreverErroAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    private static async Task EscreverErroAsync(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = message });
    }
}

