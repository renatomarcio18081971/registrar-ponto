using System.Globalization;
using RegistrarPonto.Application.Exceptions;

namespace RegistrarPonto.Application.Validation;

/// <summary>
/// Valida o formulário de cadastro/edição de perfil antes de salvar.
/// </summary>
public static class PerfilFormularioValidator
{
    public const string MensagemCamposObrigatorios =
        "Todos os campos são obrigatórios, menos Conectividade";

    public const string MensagemCpfInvalido = "CPF Inválido !";

    public const string MensagemCpfCnpjEmpregadorInvalido = DocumentoEmpregadorValidator.MensagemInvalido;

    public const string MensagemCercaVirtualMinima =
        "O valor mínimo para Cerca Virtual é de 50 metros";

    public const int CercaVirtualMinimaMetros = 50;

    /// <summary>
    /// Valida os campos obrigatórios e o CPF informado.
    /// </summary>
    public static void Validar(PerfilFormularioDados dados)
    {
        ArgumentNullException.ThrowIfNull(dados);

        if (PossuiCampoObrigatorioVazio(dados))
        {
            throw new PerfilFormularioValidationException(MensagemCamposObrigatorios);
        }

        var cpf = DocumentoFormatter.NormalizarCpf(dados.Cpf);
        if (!CpfValidator.EhValido(cpf))
        {
            throw new PerfilFormularioValidationException(MensagemCpfInvalido);
        }

        if (!DocumentoFormatter.EhDocumentoEmpregadorValido(dados.CnpjEmpregador))
        {
            throw new PerfilFormularioValidationException(MensagemCpfCnpjEmpregadorInvalido);
        }

        if (int.TryParse(
                dados.CercaVirtualTexto.Trim(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var cercaVirtualMetros)
            && cercaVirtualMetros < CercaVirtualMinimaMetros)
        {
            throw new PerfilFormularioValidationException(MensagemCercaVirtualMinima);
        }
    }

    /// <summary>
    /// Indica se o formulário possui algum dado informado pelo empregado.
    /// </summary>
    public static bool PossuiConteudoInformado(PerfilFormularioDados dados)
    {
        ArgumentNullException.ThrowIfNull(dados);

        if (!string.IsNullOrWhiteSpace(dados.Nome))
        {
            return true;
        }

        if (DocumentoFormatter.SomenteDigitos(dados.Cpf).Length > 0)
        {
            return true;
        }

        if (DocumentoFormatter.SomenteDigitos(dados.PisPasep).Length > 0)
        {
            return true;
        }

        if (DocumentoFormatter.SomenteDigitos(dados.CnpjEmpregador).Length > 0)
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(dados.LatitudeTexto))
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(dados.LongitudeTexto))
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(dados.CercaVirtualTexto))
        {
            return true;
        }

        return false;
    }

    private static bool PossuiCampoObrigatorioVazio(PerfilFormularioDados dados)
    {
        if (string.IsNullOrWhiteSpace(dados.Nome))
        {
            return true;
        }

        if (DocumentoFormatter.SomenteDigitos(dados.Cpf).Length < DocumentoFormatter.TamanhoCpf)
        {
            return true;
        }

        if (DocumentoFormatter.SomenteDigitos(dados.PisPasep).Length < DocumentoFormatter.TamanhoPisPasep)
        {
            return true;
        }

        if (DocumentoFormatter.SomenteDigitos(dados.CnpjEmpregador).Length == 0)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(dados.LatitudeTexto))
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(dados.LongitudeTexto))
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(dados.CercaVirtualTexto))
        {
            return true;
        }

        return false;
    }
}
