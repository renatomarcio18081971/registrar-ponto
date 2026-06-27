namespace RegistrarPonto.Application.Abstractions;

/// <summary>
/// Fornece o identificador único do dispositivo onde o aplicativo está instalado.
/// </summary>
public interface IDeviceIdProvider
{
    /// <summary>
    /// Obtém o identificador persistido do dispositivo ou cria um novo <see cref="Guid"/> na primeira utilização.
    /// </summary>
    Guid ObterOuCriarDeviceId();
}
