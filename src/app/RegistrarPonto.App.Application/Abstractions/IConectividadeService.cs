namespace RegistrarPonto.Application.Abstractions;

/// <summary>
/// Verifica disponibilidade de rede/internet no dispositivo.
/// </summary>
public interface IConectividadeService
{
    bool PossuiInternet();

    /// <summary>
    /// Evento disparado quando a conectividade de rede muda.
    /// </summary>
    event EventHandler? ConectividadeAlterada;
}
