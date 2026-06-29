using System.Globalization;
using System.Text;
using RegistrarPonto.Api.Application.DTOs.Exportacao;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Services.Exportacao;

/// <summary>
/// Gera arquivo TXT no layout AFD com campos de posição fixa.
/// </summary>
public sealed class AfdArquivoGerador : IFormatoArquivoGerador
{
    private const string SufixoMensagemExportacaoAfd = " para exportação AFD.";
    private const int TamanhoRegistroTipo1 = 36;
    private const int TamanhoRegistroTipo2 = 124;
    private const int TamanhoRegistroTipo3 = 47;
    private const int TamanhoRegistroTipo7 = 23;

    public string Formato => "AFD";

    public byte[] Gerar(IReadOnlyList<AfdRegistroLinhaDto> registros, AfdCabecalhoParametros cabecalho)
    {
        ArgumentNullException.ThrowIfNull(registros);
        ArgumentNullException.ThrowIfNull(cabecalho);
        ArgumentException.ThrowIfNullOrWhiteSpace(cabecalho.CnpjEmpregador);

        var registrosOrdenados = registros.OrderBy(r => r.Nsr).ToList();
        ValidarNsrs(registrosOrdenados);

        var builder = new StringBuilder();

        builder.Append(GerarRegistroTipo1(cabecalho));
        builder.Append(AfdFormatadorCampos.FimDeLinha);

        builder.Append(GerarRegistroTipo2(cabecalho));
        builder.Append(AfdFormatadorCampos.FimDeLinha);

        foreach (var registro in registrosOrdenados)
        {
            builder.Append(GerarRegistroTipo3(registro));
            builder.Append(AfdFormatadorCampos.FimDeLinha);
        }

        var conteudoSemTrailer = builder.ToString();
        var crc = AfdCrc16.Calcular(AfdFormatadorCampos.CodificarIso88591(conteudoSemTrailer));
        var totalRegistrosAntesTrailer = 2 + registrosOrdenados.Count;

        builder.Append(GerarRegistroTipo7(totalRegistrosAntesTrailer, crc));
        builder.Append(AfdFormatadorCampos.FimDeLinha);

        return AfdFormatadorCampos.CodificarIso88591(builder.ToString());
    }

    /// <summary>
    /// Registro tipo 1 — cabeçalho: NSR, identificação do REP (CNPJ) e data/hora de geração.
    /// </summary>
    internal static string GerarRegistroTipo1(AfdCabecalhoParametros cabecalho)
    {
        var registro = new StringBuilder(TamanhoRegistroTipo1)
            .Append("000000000")
            .Append('1')
            .Append(AfdFormatadorCampos.FormatarDataDdMmAaaa(cabecalho.DataGeracao))
            .Append(AfdFormatadorCampos.FormatarHoraHhMm(cabecalho.DataGeracao))
            .Append(AfdFormatadorCampos.CampoCnpjEmpregador(cabecalho.CnpjEmpregador))
            .ToString();

        ValidarTamanhoRegistro("tipo 1", registro, TamanhoRegistroTipo1);
        return registro;
    }

    /// <summary>
    /// Registro tipo 2 — identificação do empregador (124 posições):
    /// NSR(9) + tipo(1) + CNPJ(14) + razão social(100).
    /// </summary>
    internal static string GerarRegistroTipo2(AfdCabecalhoParametros cabecalho)
    {
        if (cabecalho.NsrEmpregador <= 0)
        {
            throw new DomainException("NSR do empregador é inválido" + SufixoMensagemExportacaoAfd);
        }

        if (string.IsNullOrWhiteSpace(cabecalho.RazaoSocial))
        {
            throw new DomainException("Razão social do empregador é obrigatória" + SufixoMensagemExportacaoAfd);
        }

        var razaoSocial = AfdFormatadorCampos.CampoRazaoSocialEmpregador(cabecalho.RazaoSocial);

        var registro = new StringBuilder(TamanhoRegistroTipo2)
            .Append(AfdFormatadorCampos.CampoNumerico(cabecalho.NsrEmpregador, 9))
            .Append('2')
            .Append(AfdFormatadorCampos.CampoCnpjEmpregador(cabecalho.CnpjEmpregador))
            .Append(razaoSocial)
            .ToString();

        ValidarTamanhoRegistro("tipo 2", registro, TamanhoRegistroTipo2);

        if (registro.Substring(AfdFormatadorCampos.PosicaoRazaoSocialTipo2, AfdFormatadorCampos.TamanhoRazaoSocialTipo2)
            != razaoSocial)
        {
            throw new InvalidOperationException("Campo razão social fora da posição fixa no registro tipo 2.");
        }

        return registro;
    }

    /// <summary>
    /// Registro tipo 3 — marcação (47 posições):
    /// NSR(9) + tipo(1) + data DDMMAAAA(8) + hora HHMM(4) + PIS(11) + CNPJ(14).
    /// </summary>
    internal static string GerarRegistroTipo3(AfdRegistroLinhaDto registro)
    {
        var pis = AfdFormatadorCampos.CampoPisTrabalhador(registro.PisTrabalhador);
        var cnpj = AfdFormatadorCampos.CampoCnpjEmpregador(registro.IdentificacaoEmpregador);

        var linha = new StringBuilder(TamanhoRegistroTipo3)
            .Append(AfdFormatadorCampos.CampoNumerico(registro.Nsr, 9))
            .Append('3')
            .Append(AfdFormatadorCampos.FormatarDataDdMmAaaa(registro.DataMarcacao))
            .Append(AfdFormatadorCampos.FormatarHoraHhMm(registro.DataMarcacao))
            .Append(pis)
            .Append(cnpj)
            .ToString();

        ValidarTamanhoRegistro("tipo 3", linha, TamanhoRegistroTipo3);
        AfdFormatadorCampos.ValidarSeparacaoPisCnpjNaLinhaTipo3(linha);

        if (linha.Substring(AfdFormatadorCampos.PosicaoPisTipo3, AfdFormatadorCampos.TamanhoPisTipo3) != pis
            || linha.Substring(AfdFormatadorCampos.PosicaoCnpjTipo3, AfdFormatadorCampos.TamanhoCnpjTipo3) != cnpj)
        {
            throw new InvalidOperationException("Campos PIS e CNPJ fora da posição fixa no registro tipo 3.");
        }

        return linha;
    }

    /// <summary>
    /// Registro tipo 7 — fechamento: NSR, contador de registros (tipos 1, 2 e 3) e CRC do arquivo.
    /// </summary>
    internal static string GerarRegistroTipo7(int totalRegistrosAntesTrailer, ushort crcArquivo)
    {
        var registro = new StringBuilder(TamanhoRegistroTipo7)
            .Append("999999999")
            .Append('7')
            .Append(AfdFormatadorCampos.CampoNumerico(totalRegistrosAntesTrailer, 9))
            .Append(crcArquivo.ToString("X4", CultureInfo.InvariantCulture))
            .ToString();

        ValidarTamanhoRegistro("tipo 7", registro, TamanhoRegistroTipo7);
        return registro;
    }

    private static void ValidarNsrs(IReadOnlyList<AfdRegistroLinhaDto> registros)
    {
        var nsrs = registros.Select(r => r.Nsr).ToList();

        if (nsrs.Any(nsr => nsr <= 0))
        {
            throw new DomainException("NSR inválido" + SufixoMensagemExportacaoAfd + " O NSR deve ser maior que zero.");
        }

        if (nsrs.Distinct().Count() != nsrs.Count)
        {
            throw new DomainException("NSR duplicado na exportação AFD. Cada marcação deve possuir NSR único.");
        }
    }

    private static void ValidarTamanhoRegistro(string tipo, string registro, int tamanhoEsperado)
    {
        if (registro.Length != tamanhoEsperado)
        {
            throw new InvalidOperationException(
                $"Registro {tipo} deve ter {tamanhoEsperado} caracteres; gerado com {registro.Length}.");
        }
    }
}
