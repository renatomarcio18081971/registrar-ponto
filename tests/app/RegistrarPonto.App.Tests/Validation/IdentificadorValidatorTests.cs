using RegistrarPonto.Application.Validation;

namespace RegistrarPonto.Tests.Validation;

public sealed class IdentificadorValidatorTests
{
    [Fact]
    public void GarantirId_retorna_novo_guid_quando_vazio()
    {
        var id = IdentificadorValidator.GarantirId(Guid.Empty);

        Assert.NotEqual(Guid.Empty, id);
    }

    [Fact]
    public void GarantirId_preserva_guid_informado()
    {
        var informado = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var id = IdentificadorValidator.GarantirId(informado);

        Assert.Equal(informado, id);
    }

    [Fact]
    public void ValidarIdInformado_lanca_quando_vazio()
    {
        var ex = Assert.Throws<ArgumentException>(() => IdentificadorValidator.ValidarIdInformado(Guid.Empty));

        Assert.StartsWith("Identificador é obrigatório.", ex.Message);
        Assert.Equal("id", ex.ParamName);
    }
}
