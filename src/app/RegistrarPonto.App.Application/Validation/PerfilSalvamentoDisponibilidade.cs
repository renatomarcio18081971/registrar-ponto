using RegistrarPonto.Application.Exceptions;

namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Regras de disponibilidade para salvar o perfil (internet + API).
/// </summary>
public static class PerfilSalvamentoDisponibilidade
{
    public const string MensagemIndisponivel =
        "Você está sem internet ou o serviço está fora do ar, aguarde um tempo e tente novamente";

    public const string MensagemRedeLocalIndisponivel =
        "Conecte-se ao Wi-Fi da rede local (192.168.18.70) para salvar o perfil online.";

    public static SemConexaoException CriarExcecaoIndisponivel() =>
        new(MensagemIndisponivel);

    public static SemConexaoException CriarExcecaoRedeLocalIndisponivel() =>
        new(MensagemRedeLocalIndisponivel);

    public static bool IndicaServicoForaDoAr(ApiIntegrationException excecao) =>
        excecao.StatusCode is 0 or 502 or 503 or 504 or >= 500;
}
