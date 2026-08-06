using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Garante intervalo mínimo entre marcações no mesmo dia.
/// </summary>
public static class IntervaloMarcacaoValidator
{
    public static readonly TimeSpan IntervaloMinimo = TimeSpan.FromMinutes(5);

    public static void Validar(
        DateTime dataNovaMarcacao,
        IEnumerable<Marcacao> marcacoes,
        Guid marcacaoIdIgnorar = default)
    {
        var ultimaMarcacao = marcacoes
            .Where(m => m.Id != marcacaoIdIgnorar && m.DataMarcacao.Date == dataNovaMarcacao.Date)
            .MaxBy(m => m.DataMarcacao);

        Validar(dataNovaMarcacao, ultimaMarcacao);
    }

    public static void Validar(DateTime dataNovaMarcacao, Marcacao? ultimaMarcacao)
    {
        if (ultimaMarcacao is null || ultimaMarcacao.DataMarcacao.Date != dataNovaMarcacao.Date)
        {
            return;
        }

        var intervalo = dataNovaMarcacao - ultimaMarcacao.DataMarcacao;
        if (intervalo < IntervaloMinimo)
        {
            var minutosRestantes = Math.Ceiling((IntervaloMinimo - intervalo).TotalMinutes);
            throw new IntervaloMarcacaoInvalidoException(
                $"Aguarde pelo menos 5 minutos desde a última marcação. Tente novamente em {minutosRestantes:0} minuto(s).");
        }
    }
}
