using RegistrarPonto.Api.Application.DTOs.Exportacao;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Validation;

/// <summary>
/// Valida parâmetros da exportação AFD.
/// </summary>
public static class ExportacaoAfdValidator
{
    private const string SufixoMensagemExportacaoAfd = " para exportar o arquivo AFD.";

    public static ExportacaoAfdFiltro Validar(ExportarArquivoAfdRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var (cpf, cnpj, dataInicial, dataFinal) = ValidarParametros(
            request.Cpf,
            request.Cnpj,
            request.DataInicial,
            request.DataFinal);

        return new ExportacaoAfdFiltro(cpf, cnpj, dataInicial, dataFinal);
    }

    private static (string Cpf, string Cnpj, DateTime DataInicial, DateTime DataFinal) ValidarParametros(
        string? cpf,
        string? cnpj,
        DateTime? dataInicial,
        DateTime? dataFinal)
    {
        if (string.IsNullOrWhiteSpace(cpf))
        {
            throw new DomainException(
                "Informe o parâmetro cpf" + SufixoMensagemExportacaoAfd);
        }

        if (string.IsNullOrWhiteSpace(cnpj))
        {
            throw new DomainException(
                "Informe o parâmetro cnpj" + SufixoMensagemExportacaoAfd);
        }

        if (dataInicial is null || dataInicial == default)
        {
            throw new DomainException(
                "Informe o parâmetro dataInicial no formato yyyy-MM-dd" + SufixoMensagemExportacaoAfd);
        }

        if (dataFinal is null || dataFinal == default)
        {
            throw new DomainException(
                "Informe o parâmetro dataFinal no formato yyyy-MM-dd" + SufixoMensagemExportacaoAfd);
        }

        var cpfNormalizado = DocumentoNormalizer.SomenteDigitos(cpf);
        if (cpfNormalizado.Length != 11)
        {
            throw new DomainException("CPF informado é inválido para exportação AFD.");
        }

        var cnpjNormalizado = DocumentoNormalizer.SomenteDigitos(cnpj);
        if (cnpjNormalizado.Length != 14)
        {
            throw new DomainException("CNPJ informado é inválido para exportação AFD.");
        }

        var inicio = dataInicial.Value.Date;
        var fim = dataFinal.Value.Date;

        if (inicio > fim)
        {
            throw new DomainException("A dataInicial não pode ser maior que a dataFinal.");
        }

        return (cpfNormalizado, cnpjNormalizado, inicio, fim);
    }
}
