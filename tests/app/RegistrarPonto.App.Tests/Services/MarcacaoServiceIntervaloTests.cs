using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Services;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Domain.Enums;

namespace RegistrarPonto.Tests.Services;

public sealed class MarcacaoServiceIntervaloTests
{
    [Fact]
    public async Task RegistrarAsync_DevePriorizarMensagemDeIntervalo_QuandoMenosDeCincoMinutos()
    {
        var empregadoId = Guid.NewGuid();
        var empregado = new Empregado
        {
            Id = empregadoId,
            Nome = "Usuário Teste",
            Latitude = -23.550520,
            Longitude = -46.633308,
            CercaVirtual = 10
        };

        var marcacaoRepository = new MarcacaoRepositoryFake(
            new Marcacao
            {
                Id = Guid.NewGuid(),
                EmpregadoId = empregadoId,
                Tipo = TipoMarcacao.Entrada,
                DataMarcacao = DateTime.Now.AddMinutes(-2),
                Latitude = empregado.Latitude,
                Longitude = empregado.Longitude
            });

        var service = new MarcacaoService(
            marcacaoRepository,
            new EmpregadoRepositoryFake(empregado),
            new PontoRegistroServiceFake());

        var marcacao = new Marcacao
        {
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Saida,
            DataMarcacao = DateTime.Now,
            Latitude = 0,
            Longitude = 0
        };

        var excecao = await Assert.ThrowsAsync<IntervaloMarcacaoInvalidoException>(
            () => service.RegistrarAsync(marcacao));

        Assert.Contains("5 minutos", excecao.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Single(marcacaoRepository.Marcacoes);
    }

    [Fact]
    public async Task RegistrarAsync_DevePriorizarMensagemDeCerca_QuandoIntervaloOkMasForaDoRaio()
    {
        var empregadoId = Guid.NewGuid();
        var empregado = new Empregado
        {
            Id = empregadoId,
            Nome = "Usuário Teste",
            Latitude = -23.550520,
            Longitude = -46.633308,
            CercaVirtual = 10
        };

        var marcacaoRepository = new MarcacaoRepositoryFake(
            new Marcacao
            {
                Id = Guid.NewGuid(),
                EmpregadoId = empregadoId,
                Tipo = TipoMarcacao.Entrada,
                DataMarcacao = DateTime.Now.AddMinutes(-10),
                Latitude = empregado.Latitude,
                Longitude = empregado.Longitude
            });

        var service = new MarcacaoService(
            marcacaoRepository,
            new EmpregadoRepositoryFake(empregado),
            new PontoRegistroServiceFake());

        var marcacao = new Marcacao
        {
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Saida,
            DataMarcacao = DateTime.Now,
            Latitude = -23.546000,
            Longitude = -46.633308
        };

        var excecao = await Assert.ThrowsAsync<CercaVirtualInvalidaException>(
            () => service.RegistrarAsync(marcacao));

        Assert.Equal(CercaVirtualValidator.MensagemForaDosLimites, excecao.Message);
        Assert.Single(marcacaoRepository.Marcacoes);
    }

    private sealed class EmpregadoRepositoryFake : IEmpregadoRepository
    {
        private readonly Empregado _empregado;

        public EmpregadoRepositoryFake(Empregado empregado) => _empregado = empregado;

        public Task AdicionarAsync(Empregado empregado) => Task.CompletedTask;

        public Task AtualizarAsync(Empregado empregado) => Task.CompletedTask;

        public Task RemoverAsync(Guid id) => Task.CompletedTask;

        public Task<Empregado?> ObterPorIdAsync(Guid id) =>
            Task.FromResult<Empregado?>(id == _empregado.Id ? _empregado : null);

        public Task<IEnumerable<Empregado>> ListarTodosAsync() =>
            Task.FromResult<IEnumerable<Empregado>>([_empregado]);
    }

    private sealed class MarcacaoRepositoryFake : IMarcacaoRepository
    {
        public List<Marcacao> Marcacoes { get; }

        public MarcacaoRepositoryFake(params Marcacao[] marcacoes) =>
            Marcacoes = marcacoes.ToList();

        public Task AdicionarAsync(Marcacao marcacao)
        {
            Marcacoes.Add(marcacao);
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(Marcacao marcacao) => Task.CompletedTask;

        public Task RemoverAsync(Guid id) => Task.CompletedTask;

        public Task<Marcacao?> ObterPorIdAsync(Guid id) =>
            Task.FromResult<Marcacao?>(Marcacoes.FirstOrDefault(m => m.Id == id));

        public Task<IEnumerable<Marcacao>> ListarPorEmpregadoAsync(Guid empregadoId) =>
            Task.FromResult<IEnumerable<Marcacao>>(Marcacoes.Where(m => m.EmpregadoId == empregadoId));

        public Task<Marcacao?> ObterUltimaMarcacaoDoDiaAsync(
            Guid empregadoId,
            DateTime dataReferencia,
            Guid marcacaoIdIgnorar = default)
        {
            var ultima = Marcacoes
                .Where(m => m.EmpregadoId == empregadoId
                            && m.Id != marcacaoIdIgnorar
                            && m.DataMarcacao.Date == dataReferencia.Date)
                .MaxBy(m => m.DataMarcacao);

            return Task.FromResult(ultima);
        }

        public Task<IEnumerable<Marcacao>> ListarPorEmpregadoEPeriodoAsync(
            Guid empregadoId,
            DateTime dataInicio,
            DateTime dataFim) =>
            Task.FromResult<IEnumerable<Marcacao>>(Marcacoes.Where(m =>
                m.EmpregadoId == empregadoId
                && m.DataMarcacao.Date >= dataInicio.Date
                && m.DataMarcacao.Date <= dataFim.Date));

        public Task<IReadOnlyList<Marcacao>> ListarPendentesSincronizacaoAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Marcacao>>(
                Marcacoes.Where(m => !m.SincronizadaComApi).ToList());
    }

    private sealed class ConectividadeServiceFake : IConectividadeService
    {
        public event EventHandler? ConectividadeAlterada;

        public bool PossuiInternet() => true;
    }

    private sealed class PontoRegistroServiceFake : IPontoRegistroService
    {
        public Task<DateTime> RegistrarAsync(
            Empregado empregado,
            Marcacao marcacao,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(DateTime.Now);
    }
}
