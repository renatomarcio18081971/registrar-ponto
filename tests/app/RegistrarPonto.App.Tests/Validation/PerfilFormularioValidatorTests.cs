using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Validation;

namespace RegistrarPonto.App.Tests.Validation;

public sealed class PerfilFormularioValidatorTests
{
    private static PerfilFormularioDados CriarDadosValidos() =>
        new(
            Nome: "JOÃO DA SILVA",
            Cpf: "529.982.247-25",
            PisPasep: "001.23456.78-9",
            CnpjEmpregador: "13.225.244/0001-14",
            LatitudeTexto: "-23.550520",
            LongitudeTexto: "-46.633308",
            CercaVirtualTexto: "100");

    [Fact]
    public void Validar_nao_lanca_quando_dados_estao_completos_e_cpf_valido()
    {
        var ex = Record.Exception(() => PerfilFormularioValidator.Validar(CriarDadosValidos()));

        Assert.Null(ex);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_lanca_campos_obrigatorios_quando_nome_vazio(string nome)
    {
        var dados = CriarDadosValidos() with { Nome = nome };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCamposObrigatorios, ex.Message);
    }

    [Fact]
    public void Validar_lanca_campos_obrigatorios_quando_cpf_incompleto()
    {
        var dados = CriarDadosValidos() with { Cpf = "123.456.789" };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCamposObrigatorios, ex.Message);
    }

    [Fact]
    public void Validar_lanca_cpf_invalido_quando_cpf_tem_11_digitos_mas_e_invalido()
    {
        var dados = CriarDadosValidos() with { Cpf = "111.111.111-11" };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCpfInvalido, ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123456789")]
    public void Validar_lanca_campos_obrigatorios_quando_pis_incompleto(string pis)
    {
        var dados = CriarDadosValidos() with { PisPasep = pis };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCamposObrigatorios, ex.Message);
    }

    [Fact]
    public void Validar_lanca_campos_obrigatorios_quando_latitude_vazia()
    {
        var dados = CriarDadosValidos() with { LatitudeTexto = string.Empty };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCamposObrigatorios, ex.Message);
    }

    [Fact]
    public void PossuiConteudoInformado_retorna_false_quando_formulario_esta_vazio()
    {
        var dados = new PerfilFormularioDados(
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);

        Assert.False(PerfilFormularioValidator.PossuiConteudoInformado(dados));
    }

    [Fact]
    public void PossuiConteudoInformado_retorna_true_quando_nome_foi_informado()
    {
        var dados = CriarDadosValidos() with { Nome = "MARIA" };

        Assert.True(PerfilFormularioValidator.PossuiConteudoInformado(dados));
    }

    [Fact]
    public void Validar_lanca_campos_obrigatorios_quando_cerca_virtual_vazia()
    {
        var dados = CriarDadosValidos() with { CercaVirtualTexto = string.Empty };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCamposObrigatorios, ex.Message);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("49")]
    public void Validar_lanca_cerca_virtual_minima_quando_valor_for_menor_que_50_metros(string cercaVirtual)
    {
        var dados = CriarDadosValidos() with { CercaVirtualTexto = cercaVirtual };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCercaVirtualMinima, ex.Message);
    }

    [Theory]
    [InlineData("50")]
    [InlineData("100")]
    public void Validar_nao_lanca_quando_cerca_virtual_for_maior_ou_igual_a_50_metros(string cercaVirtual)
    {
        var dados = CriarDadosValidos() with { CercaVirtualTexto = cercaVirtual };

        var ex = Record.Exception(() => PerfilFormularioValidator.Validar(dados));

        Assert.Null(ex);
    }

    [Fact]
    public void Validar_nao_lanca_quando_cpf_cnpj_empregador_e_cpf_valido()
    {
        var dados = CriarDadosValidos() with { CnpjEmpregador = "529.982.247-25" };

        var ex = Record.Exception(() => PerfilFormularioValidator.Validar(dados));

        Assert.Null(ex);
    }

    [Theory]
    [InlineData("")]
    public void Validar_lanca_campos_obrigatorios_quando_cpf_cnpj_empregador_vazio(string documento)
    {
        var dados = CriarDadosValidos() with { CnpjEmpregador = documento };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCamposObrigatorios, ex.Message);
    }

    [Theory]
    [InlineData("1234567890")]
    [InlineData("123456789012")]
    [InlineData("1234567890123")]
    public void Validar_lanca_cpf_cnpj_invalido_quando_documento_empregador_nao_tem_11_ou_14_digitos(string documento)
    {
        var dados = CriarDadosValidos() with { CnpjEmpregador = documento };

        var ex = Assert.Throws<PerfilFormularioValidationException>(() => PerfilFormularioValidator.Validar(dados));

        Assert.Equal(PerfilFormularioValidator.MensagemCpfCnpjEmpregadorInvalido, ex.Message);
    }
}
