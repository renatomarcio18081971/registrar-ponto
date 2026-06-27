using System.Text;
using RegistrarPonto.Api.Application.DTOs.Exportacao;
using RegistrarPonto.Api.Application.Services.Exportacao;
using RegistrarPonto.Api.Domain.Enums;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class AfdArquivoGeradorTests
{
    private const string CnpjEmpregador = "12345678000199";
    private const string PisTrabalhador = "12345678901";

    private static readonly AfdCabecalhoParametros CabecalhoPadrao = new()
    {
        CnpjEmpregador = CnpjEmpregador,
        NsrEmpregador = 1,
        RazaoSocial = "EMPRESA TESTE LTDA",
        DataGeracao = new DateTime(2026, 6, 24, 10, 15, 0)
    };

    [Fact]
    public void Gerar_arquivo_exemplo_extraido_pelo_usuario()
    {
        const string cnpj = "13225244000114";
        const string pis = "15245886658";

        var cabecalho = new AfdCabecalhoParametros
        {
            CnpjEmpregador = cnpj,
            NsrEmpregador = 1,
            RazaoSocial = "empresa teste",
            DataGeracao = new DateTime(2026, 6, 25, 14, 59, 0)
        };

        var registros = new List<AfdRegistroLinhaDto>
        {
            CriarRegistroUsuario(1, new DateTime(2026, 6, 25, 11, 46, 0), pis, cnpj),
            CriarRegistroUsuario(2, new DateTime(2026, 6, 25, 11, 54, 0), pis, cnpj),
            CriarRegistroUsuario(4, new DateTime(2026, 6, 25, 12, 2, 0), pis, cnpj),
            CriarRegistroUsuario(6, new DateTime(2026, 6, 25, 12, 7, 0), pis, cnpj)
        };

        var gerador = new AfdArquivoGerador();
        var bytes = gerador.Gerar(registros, cabecalho);
        var conteudo = Encoding.GetEncoding("ISO-8859-1").GetString(bytes);
        var linhas = conteudo.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(7, linhas.Length);
        Assert.Equal("000000000125062026145913225244000114", linhas[0]);
        Assert.Equal(
            "000000001213225244000114" + "empresa teste".PadRight(100),
            linhas[1]);
        Assert.Equal("00000000132506202611461524588665813225244000114", linhas[2]);
        Assert.Equal("00000000232506202611541524588665813225244000114", linhas[3]);
        Assert.Equal("00000000432506202612021524588665813225244000114", linhas[4]);
        Assert.Equal("00000000632506202612071524588665813225244000114", linhas[5]);
        Assert.Equal("999999999", linhas[6][..9]);
        Assert.Equal("7", linhas[6].Substring(9, 1));
        Assert.Equal("000000006", linhas[6].Substring(10, 9));

        var conteudoSemTrailer = string.Join(AfdFormatadorCampos.FimDeLinha, linhas[..^1]) +
                                 AfdFormatadorCampos.FimDeLinha;
        var crcEsperado = AfdCrc16.Calcular(AfdFormatadorCampos.CodificarIso88591(conteudoSemTrailer));
        Assert.Equal(crcEsperado.ToString("X4"), linhas[6][^4..]);
    }

    [Fact]
    public void GerarRegistroTipo3_preenche_pis_com_zeros_a_esquerda()
    {
        const string cnpj = "13225244000114";

        var linha = AfdArquivoGerador.GerarRegistroTipo3(new AfdRegistroLinhaDto
        {
            Nsr = 1,
            DataMarcacao = new DateTime(2026, 6, 25, 11, 46, 0),
            PisTrabalhador = "123456789",
            IdentificacaoEmpregador = cnpj
        });

        Assert.Equal("00123456789", linha.Substring(AfdFormatadorCampos.PosicaoPisTipo3, AfdFormatadorCampos.TamanhoPisTipo3));
        Assert.Equal(cnpj, linha.Substring(AfdFormatadorCampos.PosicaoCnpjTipo3, AfdFormatadorCampos.TamanhoCnpjTipo3));
    }

    [Fact]
    public void GerarRegistroTipo3_exemplo_usuario_separa_pis_11_e_cnpj_14()
    {
        const string pis = "15245886658";
        const string cnpj = "13225244000114";

        var linha = AfdArquivoGerador.GerarRegistroTipo3(new AfdRegistroLinhaDto
        {
            Nsr = 13,
            DataMarcacao = new DateTime(2026, 6, 25, 14, 22, 0),
            PisTrabalhador = pis,
            IdentificacaoEmpregador = cnpj
        });

        Assert.Equal(47, linha.Length);
        Assert.Equal(pis, linha.Substring(22, 11));
        Assert.Equal(cnpj, linha.Substring(33, 14));
        Assert.Equal("0000000133250620261422" + pis + cnpj, linha);
    }

    [Fact]
    public void GerarRegistroTipo3_exemplo_correto_nsr_13()
    {
        var linha = AfdArquivoGerador.GerarRegistroTipo3(new AfdRegistroLinhaDto
        {
            Nsr = 13,
            DataMarcacao = new DateTime(2026, 6, 25, 14, 22, 0),
            PisTrabalhador = PisTrabalhador,
            IdentificacaoEmpregador = CnpjEmpregador
        });

        Assert.Equal("00000001332506202614221234567890112345678000199", linha);
        Assert.Equal(47, linha.Length);
    }

    [Fact]
    public void GerarRegistroTipo3_separa_pis_e_cnpj_em_posicoes_fixas()
    {
        var linha = AfdArquivoGerador.GerarRegistroTipo3(new AfdRegistroLinhaDto
        {
            Nsr = 7,
            DataMarcacao = new DateTime(2026, 1, 5, 17, 45, 0),
            PisTrabalhador = "98765432100",
            IdentificacaoEmpregador = CnpjEmpregador
        });

        Assert.Equal(47, linha.Length);
        Assert.Equal("000000007", linha[..9]);
        Assert.Equal("3", linha.Substring(9, 1));
        Assert.Equal("05012026", linha.Substring(10, 8));
        Assert.Equal("1745", linha.Substring(18, 4));
        Assert.Equal("98765432100", linha.Substring(22, 11));
        Assert.Equal(CnpjEmpregador, linha.Substring(33, 14));
    }

    [Fact]
    public void Gerar_cria_arquivo_ascii_com_crlf_cabecalho_marcacoes_e_trailer_tipo_7()
    {
        var gerador = new AfdArquivoGerador();
        var registros = new List<AfdRegistroLinhaDto>
        {
            CriarRegistro(15, new DateTime(2026, 6, 23, 8, 30, 0))
        };

        var bytes = gerador.Gerar(registros, CabecalhoPadrao);
        var conteudo = Encoding.GetEncoding("ISO-8859-1").GetString(bytes);
        var linhas = conteudo.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(4, linhas.Length);
        Assert.Equal(36, linhas[0].Length);
        Assert.Equal(124, linhas[1].Length);
        Assert.Equal(47, linhas[2].Length);
        Assert.Equal(23, linhas[3].Length);
        Assert.Equal("999999999", linhas[3][..9]);
        Assert.Equal("7", linhas[3].Substring(9, 1));
        Assert.Equal("000000003", linhas[3].Substring(10, 9));
    }

    [Fact]
    public void GerarRegistroTipo2_formata_nsr_cnpj_e_razao_social()
    {
        var linha = AfdArquivoGerador.GerarRegistroTipo2(CabecalhoPadrao);

        Assert.Equal(124, linha.Length);
        Assert.Equal("000000001", linha[..9]);
        Assert.Equal("2", linha.Substring(9, 1));
        Assert.Equal(CnpjEmpregador, linha.Substring(10, 14));
        Assert.Equal("EMPRESA TESTE LTDA".PadRight(100), linha.Substring(24, 100));
    }

    [Fact]
    public void GerarRegistroTipo1_formata_nsr_data_hora_e_identificacao_rep()
    {
        var linha = AfdArquivoGerador.GerarRegistroTipo1(CabecalhoPadrao);

        Assert.Equal(36, linha.Length);
        Assert.Equal("000000000", linha[..9]);
        Assert.Equal("1", linha.Substring(9, 1));
        Assert.Equal("24062026", linha.Substring(10, 8));
        Assert.Equal("1015", linha.Substring(18, 4));
        Assert.Equal(CnpjEmpregador, linha.Substring(22, 14));
    }

    [Fact]
    public void Gerar_trailer_crc_corresponde_ao_conteudo_anterior()
    {
        var gerador = new AfdArquivoGerador();
        var registros = new List<AfdRegistroLinhaDto>
        {
            CriarRegistro(1, new DateTime(2026, 6, 23, 8, 0, 0))
        };

        var bytes = gerador.Gerar(registros, CabecalhoPadrao);
        var conteudo = Encoding.GetEncoding("ISO-8859-1").GetString(bytes);
        var linhas = conteudo.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var conteudoSemTrailer = string.Join(AfdFormatadorCampos.FimDeLinha, linhas[..^1]) +
                                  AfdFormatadorCampos.FimDeLinha;
        var crcEsperado = AfdCrc16.Calcular(AfdFormatadorCampos.CodificarIso88591(conteudoSemTrailer));

        Assert.Equal(crcEsperado.ToString("X4"), linhas[^1][^4..]);
    }

    [Fact]
    public void Gerar_lanca_quando_cnpj_empregador_for_invalido()
    {
        var ex = Assert.Throws<DomainException>(() =>
            AfdArquivoGerador.GerarRegistroTipo3(new AfdRegistroLinhaDto
            {
                Nsr = 1,
                DataMarcacao = DateTime.Now,
                PisTrabalhador = PisTrabalhador,
                IdentificacaoEmpregador = "123"
            }));

        Assert.Contains("CNPJ do empregador", ex.Message);
    }

    [Fact]
    public void Gerar_lanca_quando_pis_for_invalido()
    {
        var gerador = new AfdArquivoGerador();
        var registros = new List<AfdRegistroLinhaDto>
        {
            new()
            {
                Nsr = 1,
                DataMarcacao = new DateTime(2026, 6, 23, 8, 0, 0),
                PisTrabalhador = "00000000000",
                IdentificacaoEmpregador = CnpjEmpregador
            }
        };

        var ex = Assert.Throws<DomainException>(() => gerador.Gerar(registros, CabecalhoPadrao));
        Assert.Contains("PIS do trabalhador", ex.Message);
    }

    private static AfdRegistroLinhaDto CriarRegistro(long nsr, DateTime dataMarcacao) =>
        new()
        {
            Nsr = nsr,
            DataMarcacao = dataMarcacao,
            PisTrabalhador = PisTrabalhador,
            IdentificacaoEmpregador = CnpjEmpregador
        };

    private static AfdRegistroLinhaDto CriarRegistroUsuario(
        long nsr,
        DateTime dataMarcacao,
        string pis,
        string cnpj) =>
        new()
        {
            Nsr = nsr,
            DataMarcacao = dataMarcacao,
            PisTrabalhador = pis,
            IdentificacaoEmpregador = cnpj
        };
}
