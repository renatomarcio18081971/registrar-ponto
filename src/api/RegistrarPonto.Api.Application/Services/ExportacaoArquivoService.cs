using AutoMapper;
using Microsoft.Extensions.Logging;
using RegistrarPonto.Api.Application.DTOs.Exportacao;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Application.Services.Exportacao;
using RegistrarPonto.Api.Application.Validation;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Services;

/// <summary>
/// Orquestra exportação de arquivos (AFD e futuros formatos).
/// </summary>
public sealed class ExportacaoArquivoService : IExportacaoArquivoService
{
    private readonly IExportacaoArquivoRepository _exportacaoRepository;
    private readonly IMapper _mapper;
    private readonly AfdArquivoGerador _afdGerador;
    private readonly ILogger<ExportacaoArquivoService> _logger;

    public ExportacaoArquivoService(
        IExportacaoArquivoRepository exportacaoRepository,
        IMapper mapper,
        AfdArquivoGerador afdGerador,
        ILogger<ExportacaoArquivoService> logger)
    {
        _exportacaoRepository = exportacaoRepository;
        _mapper = mapper;
        _afdGerador = afdGerador;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ExportarArquivoAfdResult> ExportarArquivoAfdAsync(
        string? cpf,
        string? cnpj,
        DateTime? dataInicial,
        DateTime? dataFinal,
        CancellationToken cancellationToken = default)
    {
        var (cpfNormalizado, cnpjNormalizado, inicio, fim) =
            ExportacaoAfdValidator.Validar(cpf, cnpj, dataInicial, dataFinal);

        var cnpjAfd = AfdIdentificacaoNormalizer.NormalizarCnpjEmpregador(cnpjNormalizado);

        var empregador = await _exportacaoRepository.ObterEmpregadorParaAfdAsync(
            cnpjNormalizado,
            cancellationToken);

        if (empregador is null)
        {
            throw new DomainException(
                "Empregador não encontrado para exportação AFD. Cadastre o CNPJ na tabela empregador.");
        }

        _logger.LogInformation(
            "Exportação AFD iniciada para CPF {Cpf}, CNPJ {Cnpj}, período {DataInicial:yyyy-MM-dd} a {DataFinal:yyyy-MM-dd}",
            cpfNormalizado,
            cnpjNormalizado,
            inicio,
            fim);

        var consultas = await _exportacaoRepository.ListarMarcacoesParaAfdAsync(
            cpfNormalizado,
            cnpjNormalizado,
            inicio,
            fim,
            cancellationToken);

        if (consultas.Count == 0)
        {
            throw new DomainException(
                "Nenhuma marcação encontrada no período informado para exportação AFD.");
        }

        var linhasConsulta = _mapper.Map<IReadOnlyList<AfdRegistroLinhaDto>>(consultas);
        var linhas = linhasConsulta
            .Select(l => new AfdRegistroLinhaDto
            {
                Nsr = l.Nsr,
                DataMarcacao = l.DataMarcacao,
                TipoMarcacao = l.TipoMarcacao,
                PisTrabalhador = l.PisTrabalhador,
                IdentificacaoEmpregador = cnpjAfd
            })
            .ToList();

        var cabecalho = new AfdCabecalhoParametros
        {
            CnpjEmpregador = cnpjAfd,
            NsrEmpregador = empregador.Nsr,
            RazaoSocial = empregador.RazaoSocial,
            DataInicial = inicio,
            DataFinal = fim,
            DataGeracao = DateTime.Now
        };

        var conteudo = _afdGerador.Gerar(linhas, cabecalho);
        var nomeArquivo = $"AFD_{cnpjNormalizado}_{inicio:yyyyMMdd}_{fim:yyyyMMdd}.txt";

        _logger.LogInformation(
            "Exportação AFD concluída com {QuantidadeRegistros} registro(s). Arquivo {NomeArquivo}",
            linhas.Count,
            nomeArquivo);

        return new ExportarArquivoAfdResult
        {
            Conteudo = conteudo,
            NomeArquivo = nomeArquivo,
            QuantidadeRegistros = linhas.Count
        };
    }
}
