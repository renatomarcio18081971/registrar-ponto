using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Application.Mappings;
using RegistrarPonto.Api.Application.Models.Exportacao;
using RegistrarPonto.Api.Application.Services;
using RegistrarPonto.Api.Application.Services.Exportacao;
using RegistrarPonto.Api.Domain.Enums;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class ExportacaoArquivoServiceTests
{
    private const string Cpf = "12345678901";
    private const string Cnpj = "12345678000199";

    private static readonly EmpregadorAfdConsulta EmpregadorPadrao = new()
    {
        Nsr = 1,
        Cnpj = Cnpj,
        RazaoSocial = "EMPRESA TESTE LTDA"
    };

    [Fact]
    public async Task ExportarArquivoAfdAsync_lanca_quando_nao_houver_marcacoes()
    {
        var service = CriarService(new FakeExportacaoArquivoRepository([], EmpregadorPadrao));

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            service.ExportarArquivoAfdAsync(
                Cpf,
                Cnpj,
                new DateTime(2026, 6, 1),
                new DateTime(2026, 6, 30)));

        Assert.Contains("Nenhuma marcação encontrada", ex.Message);
    }

    [Fact]
    public async Task ExportarArquivoAfdAsync_lanca_quando_empregador_nao_existir()
    {
        var service = CriarService(new FakeExportacaoArquivoRepository([], null));

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            service.ExportarArquivoAfdAsync(
                Cpf,
                Cnpj,
                new DateTime(2026, 6, 1),
                new DateTime(2026, 6, 30)));

        Assert.Contains("Empregador não encontrado", ex.Message);
    }

    [Fact]
    public async Task ExportarArquivoAfdAsync_retorna_arquivo_txt_afd()
    {
        var consultas = new List<MarcacaoAfdConsulta>
        {
            new()
            {
                Nsr = 1,
                DataMarcacao = new DateTime(2026, 6, 23, 8, 0, 0),
                Tipo = TipoMarcacao.Entrada,
                Cpf = Cpf,
                PisPasep = "12345678901",
                CnpjEmpregador = Cnpj,
                RazaoSocialEmpregador = EmpregadorPadrao.RazaoSocial
            }
        };

        var service = CriarService(new FakeExportacaoArquivoRepository(consultas, EmpregadorPadrao));

        var resultado = await service.ExportarArquivoAfdAsync(
            Cpf,
            Cnpj,
            new DateTime(2026, 6, 1),
            new DateTime(2026, 6, 30));

        Assert.Equal("AFD_12345678000199_20260601_20260630.txt", resultado.NomeArquivo);
        Assert.Equal(1, resultado.QuantidadeRegistros);
        Assert.NotEmpty(resultado.Conteudo);
    }

    [Fact]
    public async Task ExportarArquivoAfdAsync_propaga_validacao_de_parametros()
    {
        var service = CriarService(new FakeExportacaoArquivoRepository([], EmpregadorPadrao));

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            service.ExportarArquivoAfdAsync(Cpf, Cnpj, null, new DateTime(2026, 6, 30)));

        Assert.Contains("dataInicial", ex.Message);
    }

    private static ExportacaoArquivoService CriarService(IExportacaoArquivoRepository repository)
    {
        var mapper = new MapperConfiguration(
            cfg => cfg.AddProfile<ExportacaoMappingProfile>(),
            NullLoggerFactory.Instance).CreateMapper();

        return new ExportacaoArquivoService(
            repository,
            mapper,
            new AfdArquivoGerador(),
            NullLogger<ExportacaoArquivoService>.Instance);
    }

    private sealed class FakeExportacaoArquivoRepository(
        IReadOnlyList<MarcacaoAfdConsulta> consultas,
        EmpregadorAfdConsulta? empregador) : IExportacaoArquivoRepository
    {
        public Task<EmpregadorAfdConsulta?> ObterEmpregadorParaAfdAsync(
            string cnpj,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(empregador);

        public Task<IReadOnlyList<MarcacaoAfdConsulta>> ListarMarcacoesParaAfdAsync(
            string cpf,
            string cnpj,
            DateTime dataInicial,
            DateTime dataFinal,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(consultas);
    }
}
