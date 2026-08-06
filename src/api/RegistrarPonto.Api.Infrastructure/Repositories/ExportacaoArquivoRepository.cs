using Dapper;
using RegistrarPonto.Api.Application.DTOs.Exportacao;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Application.Models.Exportacao;
using RegistrarPonto.Api.Domain.Enums;
using RegistrarPonto.Api.Infrastructure.Repositories.Sql;

namespace RegistrarPonto.Api.Infrastructure.Repositories;

/// <summary>
/// Consultas Dapper para exportação de arquivos.
/// </summary>
public sealed class ExportacaoArquivoRepository : IExportacaoArquivoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ExportacaoArquivoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<EmpregadorAfdConsulta?> ObterEmpregadorParaAfdAsync(
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        cnpj = DocumentoNormalizer.SomenteDigitos(cnpj);

        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<EmpregadorAfdConsulta>(
            new CommandDefinition(
                ExportacaoArquivoSql.ObterEmpregadorParaAfd,
                new { Cnpj = cnpj },
                cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task<List<MarcacaoAfdConsulta>> ListarMarcacoesParaAfdAsync(
        ExportacaoAfdFiltro filtro,
        CancellationToken cancellationToken = default)
    {
        var cpf = DocumentoNormalizer.SomenteDigitos(filtro.Cpf);
        var cnpj = DocumentoNormalizer.SomenteDigitos(filtro.Cnpj);
        var dataInicial = filtro.DataInicial;
        var dataFinal = filtro.DataFinal;

        using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var registros = await connection.QueryAsync<MarcacaoAfdConsultaRecord>(
            new CommandDefinition(
                ExportacaoArquivoSql.ListarMarcacoesParaAfd,
                new
                {
                    Cpf = cpf,
                    Cnpj = cnpj,
                    DataInicial = dataInicial.Date,
                    DataFinalExclusiva = dataFinal.Date.AddDays(1)
                },
                cancellationToken: cancellationToken));

        return registros
            .Select(r => new MarcacaoAfdConsulta
            {
                Nsr = r.Nsr,
                DataMarcacao = r.DataMarcacao,
                Tipo = (TipoMarcacao)r.Tipo,
                Cpf = r.Cpf,
                PisPasep = r.PisPasep,
                CnpjEmpregador = r.CnpjEmpregador,
                RazaoSocialEmpregador = r.RazaoSocialEmpregador
            })
            .ToList();
    }

    private sealed class MarcacaoAfdConsultaRecord
    {
        public long Nsr { get; }

        public DateTime DataMarcacao { get; }

        public int Tipo { get; }

        public string Cpf { get; set; } = string.Empty;

        public string PisPasep { get; set; } = string.Empty;

        public string CnpjEmpregador { get; set; } = string.Empty;

        public string RazaoSocialEmpregador { get; set; } = string.Empty;
    }
}
