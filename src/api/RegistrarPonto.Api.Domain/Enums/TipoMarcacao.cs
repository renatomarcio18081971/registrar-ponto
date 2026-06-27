namespace RegistrarPonto.Api.Domain.Enums;

/// <summary>
/// Tipos de marcação de ponto (espelha o domínio do app mobile).
/// </summary>
public enum TipoMarcacao
{
    Entrada = 1,
    Saida = 2,
    VoltaAlmoco = 3,
    SaidaFinal = 4
}
