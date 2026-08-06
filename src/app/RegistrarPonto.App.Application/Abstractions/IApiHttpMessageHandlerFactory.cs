namespace RegistrarPonto.Application.Abstractions;

/// <summary>
/// Cria o handler HTTP usado pelos clientes da API (permite ajustes por plataforma).
/// </summary>
public interface IApiHttpMessageHandlerFactory
{
    HttpMessageHandler Create();
}
