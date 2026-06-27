namespace RegistrarPonto.Api.Application.Helpers;

/// <summary>
/// Normaliza data/hora de marcação para persistência como horário de parede (sem fuso).
/// </summary>
public static class MarcacaoDataMarcacaoHelper
{
    public static DateTime Normalizar(DateTimeOffset offset) =>
        DateTime.SpecifyKind(offset.DateTime, DateTimeKind.Unspecified);

    public static DateTime Normalizar(DateTime dataMarcacao)
    {
        if (dataMarcacao == default)
        {
            return dataMarcacao;
        }

        return dataMarcacao.Kind switch
        {
            DateTimeKind.Unspecified => dataMarcacao,
            DateTimeKind.Local => DateTime.SpecifyKind(dataMarcacao, DateTimeKind.Unspecified),
            DateTimeKind.Utc => DateTime.SpecifyKind(dataMarcacao, DateTimeKind.Unspecified),
            _ => dataMarcacao
        };
    }
}
