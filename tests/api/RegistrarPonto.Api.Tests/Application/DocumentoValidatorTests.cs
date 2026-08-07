using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class DocumentoValidatorTests
{
    [Theory]
    [InlineData("52998224725")]
    [InlineData("529.982.247-25")]
    public void NormalizarDocumentoEmpregador_aceita_cpf(string documento)
    {
        var normalizado = DocumentoValidator.NormalizarDocumentoEmpregador(documento);

        Assert.Equal("52998224725", normalizado);
    }

    [Theory]
    [InlineData("12345678000199")]
    [InlineData("12.345.678/0001-99")]
    public void NormalizarDocumentoEmpregador_aceita_cnpj(string documento)
    {
        var normalizado = DocumentoValidator.NormalizarDocumentoEmpregador(documento);

        Assert.Equal("12345678000199", normalizado);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("123456789012")]
    [InlineData("123456789012345")]
    public void NormalizarDocumentoEmpregador_rejeita_tamanho_invalido(string documento)
    {
        var ex = Assert.Throws<DomainException>(
            () => DocumentoValidator.NormalizarDocumentoEmpregador(documento));

        Assert.Equal("CPF/CNPJ inválido.", ex.Message);
    }
}
