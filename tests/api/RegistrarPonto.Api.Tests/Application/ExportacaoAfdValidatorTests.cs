using RegistrarPonto.Api.Application.DTOs.Exportacao;
using RegistrarPonto.Api.Application.Validation;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class ExportacaoAfdValidatorTests
{
    [Fact]
    public void Validar_lanca_quando_cpf_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar(new ExportarArquivoAfdRequest
            {
                Cpf = null,
                Cnpj = "12345678000199",
                DataInicial = DateTime.Today,
                DataFinal = DateTime.Today
            }));

        Assert.Contains("parâmetro cpf", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_cnpj_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar(new ExportarArquivoAfdRequest
            {
                Cpf = "12345678901",
                Cnpj = null,
                DataInicial = DateTime.Today,
                DataFinal = DateTime.Today
            }));

        Assert.Contains("parâmetro cnpj", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_data_inicial_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar(new ExportarArquivoAfdRequest
            {
                Cpf = "12345678901",
                Cnpj = "12345678000199",
                DataInicial = null,
                DataFinal = DateTime.Today
            }));

        Assert.Contains("dataInicial", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_data_final_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar(new ExportarArquivoAfdRequest
            {
                Cpf = "12345678901",
                Cnpj = "12345678000199",
                DataInicial = DateTime.Today,
                DataFinal = null
            }));

        Assert.Contains("dataFinal", ex.Message);
    }

    [Fact]
    public void Validar_lanca_quando_periodo_e_invalido()
    {
        var ex = Assert.Throws<DomainException>(() =>
            ExportacaoAfdValidator.Validar(new ExportarArquivoAfdRequest
            {
                Cpf = "12345678901",
                Cnpj = "12345678000199",
                DataInicial = new DateTime(2026, 6, 10),
                DataFinal = new DateTime(2026, 6, 1)
            }));

        Assert.Contains("dataInicial não pode ser maior", ex.Message);
    }

    [Fact]
    public void Validar_normaliza_cpf_e_cnpj()
    {
        var resultado = ExportacaoAfdValidator.Validar(new ExportarArquivoAfdRequest
        {
            Cpf = "123.456.789-01",
            Cnpj = "12.345.678/0001-99",
            DataInicial = new DateTime(2026, 6, 1),
            DataFinal = new DateTime(2026, 6, 30)
        });

        Assert.Equal("12345678901", resultado.Cpf);
        Assert.Equal("12345678000199", resultado.Cnpj);
        Assert.Equal(new DateTime(2026, 6, 1), resultado.DataInicial);
        Assert.Equal(new DateTime(2026, 6, 30), resultado.DataFinal);
    }
}
