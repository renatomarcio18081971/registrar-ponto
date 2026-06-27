using RegistrarPonto.Api.Application.Validation;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class ExportacaoAfdValidatorTests
{
    [Fact]
    public void Validar_lanca_quando_cpf_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar(null, "12345678000199", DateTime.Today, DateTime.Today));

        Assert.Contains("parâmetro cpf", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_cnpj_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar("12345678901", null, DateTime.Today, DateTime.Today));

        Assert.Contains("parâmetro cnpj", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_data_inicial_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar("12345678901", "12345678000199", null, DateTime.Today));

        Assert.Contains("dataInicial", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_data_final_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar("12345678901", "12345678000199", DateTime.Today, null));

        Assert.Contains("dataFinal", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_periodo_e_invalido()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar(
                "12345678901",
                "12345678000199",
                new DateTime(2026, 6, 10),
                new DateTime(2026, 6, 1)));

        Assert.Contains("dataInicial não pode ser maior", ex.Message);
    }

    [Fact]
    public void Validar_normaliza_cpf_e_cnpj()
    {
        var resultado = ExportacaoAfdValidator.Validar(
            "123.456.789-01",
            "12.345.678/0001-99",
            new DateTime(2026, 6, 1),
            new DateTime(2026, 6, 30));

        Assert.Equal("12345678901", resultado.Cpf);
        Assert.Equal("12345678000199", resultado.Cnpj);
        Assert.Equal(new DateTime(2026, 6, 1), resultado.DataInicial);
        Assert.Equal(new DateTime(2026, 6, 30), resultado.DataFinal);
    }
}
