using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Services.Exportacao;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class AfdIdentificacaoNormalizerTests
{
    [Fact]
    public void NormalizarPisTrabalhador_normaliza_pis_com_11_digitos()
    {
        var pis = AfdIdentificacaoNormalizer.NormalizarPisTrabalhador("588.442.680-00");

        Assert.Equal("58844268000", pis);
    }

    [Fact]
    public void NormalizarPisTrabalhador_preenche_zeros_a_esquerda_quando_pis_tiver_menos_de_11_digitos()
    {
        var pis = AfdIdentificacaoNormalizer.NormalizarPisTrabalhador("123456789");

        Assert.Equal("00123456789", pis);
        Assert.Equal(11, pis.Length);
    }

    [Fact]
    public void NormalizarPisTrabalhador_nao_usa_cpf_quando_pis_informado()
    {
        var pis = AfdIdentificacaoNormalizer.NormalizarPisTrabalhador("15245886658");

        Assert.Equal("15245886658", pis);
    }

    [Fact]
    public void NormalizarPisTrabalhador_lanca_quando_pis_ausente()
    {
        var ex = Assert.Throws<DomainException>(() =>
            AfdIdentificacaoNormalizer.NormalizarPisTrabalhador(string.Empty));

        Assert.Contains("PIS/PASEP", ex.Message);
        Assert.Contains("obrigatório", ex.Message);
    }

    [Fact]
    public void GerarRegistroTipo3_usa_somente_pis_cadastrado()
    {
        const string pis = "15245886658";
        const string cnpj = "13225244000114";

        var linha = AfdArquivoGerador.GerarRegistroTipo3(new()
        {
            Nsr = 1,
            DataMarcacao = new DateTime(2026, 6, 25, 11, 46, 0),
            PisTrabalhador = AfdIdentificacaoNormalizer.NormalizarPisTrabalhador(pis),
            IdentificacaoEmpregador = cnpj
        });

        Assert.Equal("00000000132506202611461524588665813225244000114", linha);
        Assert.Equal(pis, linha.Substring(AfdFormatadorCampos.PosicaoPisTipo3, AfdFormatadorCampos.TamanhoPisTipo3));
    }

    [Fact]
    public void NormalizarCnpjEmpregador_exige_14_digitos_sem_truncar()
    {
        var ex = Assert.Throws<DomainException>(() =>
            AfdIdentificacaoNormalizer.NormalizarCnpjEmpregador("000001"));

        Assert.Contains("14 dígitos", ex.Message);
    }

    [Fact]
    public void NormalizarPisTrabalhador_rejeita_mais_de_11_digitos()
    {
        var ex = Assert.Throws<DomainException>(() =>
            AfdIdentificacaoNormalizer.NormalizarPisTrabalhador("152458866581"));

        Assert.Contains("11 dígitos", ex.Message);
    }

    [Fact]
    public void GerarRegistroTipo3_nao_mistura_pis_e_cnpj_quando_cnpj_curto_seria_rejeitado()
    {
        var ex = Assert.Throws<DomainException>(() =>
            AfdArquivoGerador.GerarRegistroTipo3(new()
            {
                Nsr = 13,
                DataMarcacao = new DateTime(2026, 6, 25, 14, 22, 0),
                PisTrabalhador = "58844268000",
                IdentificacaoEmpregador = "1"
            }));

        Assert.Contains("CNPJ do empregador", ex.Message);
    }

    [Fact]
    public void GerarRegistroTipo3_mantem_pis_e_cnpj_em_blocos_distintos()
    {
        const string pis = "58844268000";
        const string cnpj = "12345678000199";

        var linha = AfdArquivoGerador.GerarRegistroTipo3(new()
        {
            Nsr = 13,
            DataMarcacao = new DateTime(2026, 6, 25, 14, 22, 0),
            PisTrabalhador = pis,
            IdentificacaoEmpregador = cnpj
        });

        Assert.Equal(pis, linha.Substring(AfdFormatadorCampos.PosicaoPisTipo3, AfdFormatadorCampos.TamanhoPisTipo3));
        Assert.Equal(cnpj, linha.Substring(AfdFormatadorCampos.PosicaoCnpjTipo3, AfdFormatadorCampos.TamanhoCnpjTipo3));
    }
}
