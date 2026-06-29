using System.Globalization;
using System.Text;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Services.Exportacao;

/// <summary>
/// Formatação de campos fixos do layout AFD.
/// </summary>
internal static class AfdFormatadorCampos
{
    public const string FimDeLinha = "\r\n";
    private const string SufixoMensagemExportacaoAfd = " para exportação AFD.";

    public const int PosicaoPisTipo3 = 22;
    public const int TamanhoPisTipo3 = 11;
    public const int PosicaoCnpjTipo3 = 33;
    public const int TamanhoCnpjTipo3 = 14;
    public const int PosicaoRazaoSocialTipo2 = 24;
    public const int TamanhoRazaoSocialTipo2 = 100;

    public static string CampoNumerico(long valor, int tamanho)
    {
        var texto = valor.ToString(CultureInfo.InvariantCulture);
        if (texto.Length > tamanho)
        {
            return texto[^tamanho..];
        }

        return texto.PadLeft(tamanho, '0');
    }

    /// <summary>
    /// PIS do trabalhador — exatamente 11 dígitos (posições 23–33), com zeros à esquerda.
    /// </summary>
    public static string CampoPisTrabalhador(string pisNormalizado)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(pisNormalizado);

        if (digitos.Length > TamanhoPisTipo3)
        {
            throw new DomainException(
                "PIS do trabalhador é inválido" + SufixoMensagemExportacaoAfd + " O campo deve conter no máximo 11 dígitos.");
        }

        if (digitos.Length == 0 || digitos.All(c => c == '0'))
        {
            throw new DomainException(
                "PIS do trabalhador é inválido" + SufixoMensagemExportacaoAfd + " Informe 11 dígitos numéricos.");
        }

        return digitos.PadLeft(TamanhoPisTipo3, '0');
    }

    /// <summary>
    /// CNPJ do empregador — exatamente 14 dígitos (posições 34–47), sem completar valor incompleto.
    /// </summary>
    public static string CampoCnpjEmpregador(string cnpjNormalizado) =>
        FormatarCampoNumericoExato(
            DocumentoNormalizer.SomenteDigitos(cnpjNormalizado),
            TamanhoCnpjTipo3,
            "CNPJ do empregador");

    public static string CampoRazaoSocialEmpregador(string? razaoSocial) =>
        CampoAlfanumerico(razaoSocial, TamanhoRazaoSocialTipo2);

    public static string CampoAlfanumerico(string? valor, int tamanho)
    {
        var texto = valor ?? string.Empty;
        if (texto.Length > tamanho)
        {
            return texto[..tamanho];
        }

        return texto.PadRight(tamanho, ' ');
    }

    public static string FormatarDataDdMmAaaa(DateTime data)
    {
        var texto = data.ToString("ddMMyyyy", CultureInfo.InvariantCulture);
        if (texto.Length != 8)
        {
            throw new InvalidOperationException($"Data AFD deve ter 8 caracteres (DDMMAAAA); gerado '{texto}'.");
        }

        return texto;
    }

    public static string FormatarHoraHhMm(DateTime dataHora)
    {
        var texto = dataHora.ToString("HHmm", CultureInfo.InvariantCulture);
        if (texto.Length != 4)
        {
            throw new InvalidOperationException($"Hora AFD deve ter 4 caracteres (HHMM); gerado '{texto}'.");
        }

        return texto;
    }

    public static void ValidarSeparacaoPisCnpjNaLinhaTipo3(string linha)
    {
        if (linha.Length < PosicaoCnpjTipo3 + TamanhoCnpjTipo3)
        {
            throw new InvalidOperationException("Linha tipo 3 incompleta para validação de PIS e CNPJ.");
        }

        var pis = linha.Substring(PosicaoPisTipo3, TamanhoPisTipo3);
        var cnpj = linha.Substring(PosicaoCnpjTipo3, TamanhoCnpjTipo3);

        if (pis.Length != TamanhoPisTipo3 || !pis.All(char.IsDigit))
        {
            throw new InvalidOperationException("Campo PIS da linha tipo 3 deve conter 11 dígitos.");
        }

        if (cnpj.Length != TamanhoCnpjTipo3 || !cnpj.All(char.IsDigit))
        {
            throw new InvalidOperationException("Campo CNPJ da linha tipo 3 deve conter 14 dígitos.");
        }
    }

    public static byte[] CodificarIso88591(string conteudo) =>
        Encoding.GetEncoding("ISO-8859-1").GetBytes(conteudo);

    private static string FormatarCampoNumericoExato(string digitos, int tamanho, string nomeCampo)
    {
        if (digitos.Length != tamanho)
        {
            throw new DomainException(
                $"{nomeCampo} é inválido{SufixoMensagemExportacaoAfd} Informe {tamanho} dígitos numéricos.");
        }

        return digitos;
    }
}
