using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Tests.Validation;

/// <summary>
/// Testes unitários da validação de cerca virtual (geofencing) para marcação de ponto.
/// </summary>
public class CercaVirtualValidatorTests
{
    private static Empregado CriarEmpregadoComCerca(double latitude, double longitude, int raioMetros) =>
        new()
        {
            Id = Guid.NewGuid(),
            Nome = "Usuário Teste",
            Latitude = latitude,
            Longitude = longitude,
            CercaVirtual = raioMetros
        };

    [Fact]
    public void CercaConfigurada_DeveRetornarFalso_QuandoRaioForZero()
    {
        var empregado = CriarEmpregadoComCerca(-23.550520, -46.633308, 0);

        Assert.False(CercaVirtualValidator.CercaConfigurada(empregado));
    }

    [Fact]
    public void CercaConfigurada_DeveRetornarVerdadeiro_QuandoCoordenadasERaioEstiveremDefinidos()
    {
        var empregado = CriarEmpregadoComCerca(-23.550520, -46.633308, 150);

        Assert.True(CercaVirtualValidator.CercaConfigurada(empregado));
    }

    [Fact]
    public void EstaDentroDaCerca_DevePermitir_QuandoCercaNaoEstiverConfigurada()
    {
        var empregado = CriarEmpregadoComCerca(-23.550520, -46.633308, 0);

        var resultado = CercaVirtualValidator.EstaDentroDaCerca(empregado, 0, 0);

        Assert.True(resultado);
    }

    [Fact]
    public void EstaDentroDaCerca_DevePermitir_QuandoLocalizacaoEstiverNoCentro()
    {
        const double latitude = -23.550520;
        const double longitude = -46.633308;
        var empregado = CriarEmpregadoComCerca(latitude, longitude, 150);

        var resultado = CercaVirtualValidator.EstaDentroDaCerca(empregado, latitude, longitude);

        Assert.True(resultado);
    }

    [Fact]
    public void EstaDentroDaCerca_DevePermitir_QuandoDistanciaForMenorQueORaio()
    {
        var empregado = CriarEmpregadoComCerca(-23.550520, -46.633308, 150);

        // Ponto aproximadamente 80 metros ao norte do centro.
        var resultado = CercaVirtualValidator.EstaDentroDaCerca(empregado, -23.549800, -46.633308);

        Assert.True(resultado);
    }

    [Fact]
    public void EstaDentroDaCerca_DeveBloquear_QuandoDistanciaForMaiorQueORaio()
    {
        var empregado = CriarEmpregadoComCerca(-23.550520, -46.633308, 150);

        // Ponto aproximadamente 500 metros ao norte do centro.
        var resultado = CercaVirtualValidator.EstaDentroDaCerca(empregado, -23.546000, -46.633308);

        Assert.False(resultado);
    }

    [Fact]
    public void EstaDentroDaCerca_DevePermitir_QuandoDistanciaForIgualAoRaio()
    {
        const double latitude = -23.550520;
        const double longitude = -46.633308;
        var empregado = CriarEmpregadoComCerca(latitude, longitude, 10);

        // Ponto a aproximadamente 10 metros ao norte do centro.
        var resultado = CercaVirtualValidator.EstaDentroDaCerca(empregado, -23.550430, longitude);

        Assert.True(resultado);
    }

    [Fact]
    public void EstaDentroDaCerca_DevePermitir_QuandoPrecisaoGpsCompensarDistanciaLevementeMaiorQueORaio()
    {
        const double latitude = -23.550520;
        const double longitude = -46.633308;
        var empregado = CriarEmpregadoComCerca(latitude, longitude, 10);

        var distancia = CercaVirtualValidator.CalcularDistanciaMetros(latitude, longitude, -23.550430, longitude);
        Assert.True(distancia > 10);

        var resultado = CercaVirtualValidator.EstaDentroDaCerca(
            empregado,
            -23.550430,
            longitude,
            precisaoGpsMetros: distancia - 10 + 0.5);

        Assert.True(resultado);
    }

    [Fact]
    public void EstaDentroDaCerca_DeveBloquear_QuandoGpsRetornarCoordenadasInvalidas()
    {
        var empregado = CriarEmpregadoComCerca(-23.550520, -46.633308, 150);

        var resultado = CercaVirtualValidator.EstaDentroDaCerca(empregado, 0, 0);

        Assert.False(resultado);
    }

    [Fact]
    public void CalcularDistanciaMetros_DeveRetornarZero_ParaMesmoPonto()
    {
        const double latitude = -23.550520;
        const double longitude = -46.633308;

        var distancia = CercaVirtualValidator.CalcularDistanciaMetros(
            latitude,
            longitude,
            latitude,
            longitude);

        Assert.Equal(0, distancia, precision: 1);
    }

    [Fact]
    public void MensagemForaDosLimites_DeveConterTextoEsperadoPelaRegraDeNegocio()
    {
        Assert.Equal(
            "Você não está nos limites permitidos para bater ponto.",
            CercaVirtualValidator.MensagemForaDosLimites);
    }
}

