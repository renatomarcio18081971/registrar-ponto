namespace RegistrarPonto.Application.Abstractions;

/// <summary>
/// Verifica disponibilidade de rede/internet no dispositivo.
/// </summary>
public interface IConectividadeService
{
    bool PossuiInternet();

    /// <summary>
    /// Indica se há Wi-Fi ou ethernet para alcançar a API em IP privado (LAN).
    /// </summary>
    bool PossuiRedeLocalParaApi();

    /// <summary>
    /// Evento disparado quando a conectividade de rede muda.
    /// </summary>
    event EventHandler? ConectividadeAlterada;
}
