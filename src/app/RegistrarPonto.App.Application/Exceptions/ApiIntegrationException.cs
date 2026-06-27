namespace RegistrarPonto.Application.Exceptions;

/// <summary>
/// Erro retornado pela API ou na comunicação HTTP.
/// </summary>
public sealed class ApiIntegrationException : Exception
{
    public int StatusCode { get; }

    public ApiIntegrationException(string message, int statusCode = 0)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
