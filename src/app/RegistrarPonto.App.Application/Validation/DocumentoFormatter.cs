namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Formata e normaliza documentos brasileiros (CPF, PIS/PASEP e CNPJ).
/// </summary>
public static class DocumentoFormatter
{
    /// <summary>
    /// Remove caracteres não numéricos do valor informado.
    /// </summary>
    public static string SomenteDigitos(string? valor) =>
        string.IsNullOrWhiteSpace(valor)
            ? string.Empty
            : new string(valor.Where(char.IsDigit).ToArray());

    /// <summary>
    /// Normaliza o CPF mantendo apenas os 11 dígitos.
    /// </summary>
    public static string NormalizarCpf(string? cpf) =>
        SomenteDigitos(cpf);

    /// <summary>
    /// Normaliza o PIS/PASEP mantendo apenas os 11 dígitos.
    /// </summary>
    public static string NormalizarPisPasep(string? pisPasep) =>
        SomenteDigitos(pisPasep);

    public const int TamanhoCpf = 11;
    public const int TamanhoPisPasep = 11;
    public const int TamanhoCnpj = 14;

    /// <summary>
    /// Limita a quantidade de dígitos numéricos.
    /// </summary>
    public static string LimitarDigitos(string? valor, int maxDigitos)
    {
        var digitos = SomenteDigitos(valor);
        return digitos.Length <= maxDigitos ? digitos : digitos[..maxDigitos];
    }

    /// <summary>
    /// Preenche com zeros à esquerda até o tamanho informado.
    /// </summary>
    public static string CompletarDigitosEsquerda(string digitos, int tamanho) =>
        digitos.PadLeft(tamanho, '0');

    /// <summary>
    /// Normaliza os dígitos ao confirmar o campo (perda de foco).
    /// Para PIS/PASEP, completa com zeros à esquerda quando houver dígitos incompletos.
    /// </summary>
    public static string PrepararDigitosAoConfirmar(string? valor, int maxDigitos, bool completarZerosEsquerda = false)
    {
        var digitos = LimitarDigitos(valor, maxDigitos);
        if (digitos.Length == 0)
        {
            return digitos;
        }

        if (completarZerosEsquerda && digitos.Length < maxDigitos)
        {
            digitos = CompletarDigitosEsquerda(digitos, maxDigitos);
        }

        return digitos;
    }

    /// <summary>
    /// Normaliza o CNPJ mantendo apenas os 14 dígitos.
    /// </summary>
    public static string NormalizarCnpj(string? cnpj) =>
        SomenteDigitos(cnpj);

    /// <summary>
    /// Aplica a máscara de CPF (000.000.000-00) conforme o empregado digita.
    /// </summary>
    public static string FormatarCpf(string? valor)
    {
        var digitos = NormalizarCpf(valor);
        if (digitos.Length > 11)
        {
            digitos = digitos[..11];
        }

        return digitos.Length switch
        {
            <= 3 => digitos,
            <= 6 => $"{digitos[..3]}.{digitos[3..]}",
            <= 9 => $"{digitos[..3]}.{digitos[3..6]}.{digitos[6..]}",
            _ => $"{digitos[..3]}.{digitos[3..6]}.{digitos[6..9]}-{digitos[9..]}"
        };
    }

    /// <summary>
    /// Aplica a máscara de PIS/PASEP (000.00000.00-0) conforme o empregado digita.
    /// </summary>
    public static string FormatarPisPasep(string? valor)
    {
        var digitos = NormalizarPisPasep(valor);
        if (digitos.Length > 11)
        {
            digitos = digitos[..11];
        }

        return digitos.Length switch
        {
            <= 3 => digitos,
            <= 8 => $"{digitos[..3]}.{digitos[3..]}",
            <= 10 => $"{digitos[..3]}.{digitos[3..8]}.{digitos[8..]}",
            _ => $"{digitos[..3]}.{digitos[3..8]}.{digitos[8..10]}-{digitos[10..]}"
        };
    }

    /// <summary>
    /// Aplica a máscara de CNPJ (00.000.000/0000-00) conforme o empregado digita.
    /// </summary>
    public static string FormatarCnpj(string? valor)
    {
        var digitos = NormalizarCnpj(valor);
        if (digitos.Length > 14)
        {
            digitos = digitos[..14];
        }

        return digitos.Length switch
        {
            <= 2 => digitos,
            <= 5 => $"{digitos[..2]}.{digitos[2..]}",
            <= 8 => $"{digitos[..2]}.{digitos[2..5]}.{digitos[5..]}",
            <= 12 => $"{digitos[..2]}.{digitos[2..5]}.{digitos[5..8]}/{digitos[8..]}",
            _ => $"{digitos[..2]}.{digitos[2..5]}.{digitos[5..8]}/{digitos[8..12]}-{digitos[12..]}"
        };
    }

    /// <summary>
    /// Formata CPF (11 dígitos) ou CNPJ (14 dígitos) conforme a quantidade informada.
    /// </summary>
    public static string FormatarCpfCnpj(string? valor)
    {
        var digitos = SomenteDigitos(valor);
        return digitos.Length <= TamanhoCpf
            ? FormatarCpf(digitos)
            : FormatarCnpj(LimitarDigitos(digitos, TamanhoCnpj));
    }

    /// <summary>
    /// Indica se o documento do empregador possui 11 (CPF) ou 14 (CNPJ) dígitos.
    /// </summary>
    public static bool EhDocumentoEmpregadorValido(string? valor)
    {
        var tamanho = SomenteDigitos(valor).Length;
        return tamanho is TamanhoCpf or TamanhoCnpj;
    }
}

