using RegistrarPonto.Application.Validation;

namespace RegistrarPonto.App.Tests.Validation;

public sealed class DocumentoFormatterTests
{
    [Fact]
    public void PrepararDigitosAoConfirmar_completa_pis_com_zeros_a_esquerda()
    {
        var digitos = DocumentoFormatter.PrepararDigitosAoConfirmar(
            "123456789",
            DocumentoFormatter.TamanhoPisPasep,
            completarZerosEsquerda: true);

        Assert.Equal("00123456789", digitos);
    }

    [Fact]
    public void PrepararDigitosAoConfirmar_nao_completa_cpf_com_zeros()
    {
        var digitos = DocumentoFormatter.PrepararDigitosAoConfirmar(
            "123456789",
            DocumentoFormatter.TamanhoCpf,
            completarZerosEsquerda: false);

        Assert.Equal("123456789", digitos);
    }

    [Fact]
    public void FormatarCpf_preserva_todos_os_11_digitos_na_mascara()
    {
        const string cpf = "12345678901";
        var formatado = DocumentoFormatter.FormatarCpf(cpf);

        Assert.Equal("123.456.789-01", formatado);
        Assert.Equal(cpf, DocumentoFormatter.SomenteDigitos(formatado));
    }

    [Fact]
    public void FormatarPisPasep_preserva_todos_os_11_digitos_apos_completar()
    {
        const string pis = "00123456789";
        var formatado = DocumentoFormatter.FormatarPisPasep(pis);

        Assert.Equal("001.23456.78-9", formatado);
        Assert.Equal(pis, DocumentoFormatter.SomenteDigitos(formatado));
    }

    [Fact]
    public void FormatarCnpj_preserva_todos_os_14_digitos_na_mascara()
    {
        const string cnpj = "13225244000114";
        var formatado = DocumentoFormatter.FormatarCnpj(cnpj);

        Assert.Equal("13.225.244/0001-14", formatado);
        Assert.Equal(cnpj, DocumentoFormatter.SomenteDigitos(formatado));
    }

    [Theory]
    [InlineData("52998224725", "529.982.247-25")]
    [InlineData("13225244000114", "13.225.244/0001-14")]
    public void FormatarCpfCnpj_aplica_mascara_conforme_quantidade_de_digitos(string digitos, string esperado)
    {
        Assert.Equal(esperado, DocumentoFormatter.FormatarCpfCnpj(digitos));
    }

    [Theory]
    [InlineData("52998224725", true)]
    [InlineData("13225244000114", true)]
    [InlineData("1234567890", false)]
    [InlineData("1234567890123", false)]
    public void EhDocumentoEmpregadorValido_retorna_true_apenas_para_11_ou_14_digitos(string digitos, bool esperado)
    {
        Assert.Equal(esperado, DocumentoFormatter.EhDocumentoEmpregadorValido(digitos));
    }
}
