namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Prepara a data/hora da marcação para envio à API como horário de parede local.
/// </summary>
public static class MarcacaoDataMarcacaoHelper
{
    public static DateTime ParaEnvioApi(DateTime dataMarcacao)
    {
        if (dataMarcacao == default)
        {
            return dataMarcacao;
        }

        var valor = dataMarcacao.Kind switch
        {
            DateTimeKind.Utc => dataMarcacao.ToLocalTime(),
            _ => dataMarcacao
        };

        return DateTime.SpecifyKind(valor, DateTimeKind.Unspecified);
    }
}
