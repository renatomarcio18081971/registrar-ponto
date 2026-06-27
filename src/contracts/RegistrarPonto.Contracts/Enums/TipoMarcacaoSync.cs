namespace RegistrarPonto.Contracts.Enums;

/// <summary>
/// Tipo de marcação compartilhado entre app e API na sincronização.
/// </summary>
public enum TipoMarcacaoSync
{
    Entrada = 1,
    Saida = 2,
    VoltaAlmoco = 3,
    SaidaFinal = 4
}
