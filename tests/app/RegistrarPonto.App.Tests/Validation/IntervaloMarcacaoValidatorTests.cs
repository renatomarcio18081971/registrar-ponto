using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Domain.Enums;

namespace RegistrarPonto.Tests.Validation;

public sealed class IntervaloMarcacaoValidatorTests
{
    [Fact]
    public void Validar_DeveLancarExcecao_QuandoIntervaloForMenorQueCincoMinutos()
    {
        var agora = new DateTime(2026, 6, 27, 10, 4, 0);
        var marcacoes = new[]
        {
            new Marcacao
            {
                Id = Guid.NewGuid(),
                EmpregadoId = Guid.NewGuid(),
                Tipo = TipoMarcacao.Entrada,
                DataMarcacao = new DateTime(2026, 6, 27, 10, 0, 0)
            }
        };

        var excecao = Assert.Throws<IntervaloMarcacaoInvalidoException>(
            () => IntervaloMarcacaoValidator.Validar(agora, marcacoes));

        Assert.Contains("5 minutos", excecao.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validar_NaoDeveLancar_QuandoIntervaloForMaiorOuIgualACincoMinutos()
    {
        var agora = new DateTime(2026, 6, 27, 10, 5, 0);
        var marcacoes = new[]
        {
            new Marcacao
            {
                Id = Guid.NewGuid(),
                EmpregadoId = Guid.NewGuid(),
                Tipo = TipoMarcacao.Entrada,
                DataMarcacao = new DateTime(2026, 6, 27, 10, 0, 0)
            }
        };

        // Act
        var exception = Record.Exception(() => IntervaloMarcacaoValidator.Validar(agora, marcacoes));

        // Assert
        Assert.Null(exception); // garante que não houve exceção
    }
}
