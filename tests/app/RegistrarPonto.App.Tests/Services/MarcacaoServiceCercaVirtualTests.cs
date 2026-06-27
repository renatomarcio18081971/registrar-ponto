using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Services;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Domain.Enums;

namespace RegistrarPonto.Tests.Services;

/// <summary>
/// Testes do fluxo de marcação de ponto relacionados à cerca virtual.
/// </summary>
public class MarcacaoServiceCercaVirtualTests
{
    [Fact]
    public async Task RegistrarAsync_DeveLancarExcecao_QuandoEmpregadoEstiverForaDaCercaVirtual()
    {
        var empregadoId = Guid.NewGuid();
        var empregado = new Empregado
        {
            Id = empregadoId,
            Nome = "Usuário Teste",
            Cpf = "52998224725",
            PisPasep = "12345678901",
            CnpjEmpregador = "12345678000195",
            Latitude = -23.550520,
            Longitude = -46.633308,
            CercaVirtual = 150
        };

        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake();
        var service = new MarcacaoService(
            marcacaoRepository,
            empregadoRepository,
            new PontoRegistroServiceFake());

        var marcacao = new Marcacao
        {
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Entrada,
            Latitude = -23.546000,
            Longitude = -46.633308
        };

        var excecao = await Assert.ThrowsAsync<CercaVirtualInvalidaException>(
            () => service.RegistrarAsync(marcacao));

        Assert.Equal(CercaVirtualValidator.MensagemForaDosLimites, excecao.Message);
        Assert.Empty(marcacaoRepository.Marcacoes);
    }

    [Fact]
    public async Task RegistrarAsync_DeveRegistrar_QuandoEmpregadoEstiverDentroDaCercaVirtualDeDezMetros()
    {
        var empregadoId = Guid.NewGuid();
        const double latitude = -23.550520;
        const double longitude = -46.633308;
        var empregado = new Empregado
        {
            Id = empregadoId,
            Nome = "Usuário Teste",
            Cpf = "52998224725",
            PisPasep = "12345678901",
            CnpjEmpregador = "12345678000195",
            Latitude = latitude,
            Longitude = longitude,
            CercaVirtual = 10
        };

        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake();
        var service = new MarcacaoService(
            marcacaoRepository,
            empregadoRepository,
            new PontoRegistroServiceFake());

        var marcacao = new Marcacao
        {
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Entrada,
            Latitude = latitude,
            Longitude = longitude
        };

        var registrada = await service.RegistrarAsync(marcacao);

        Assert.NotEqual(Guid.Empty, registrada.Id);
        Assert.Single(marcacaoRepository.Marcacoes);
    }

    [Fact]
    public async Task RegistrarAsync_DeveRegistrar_QuandoEmpregadoEstiverDentroDaCercaVirtual()
    {
        var empregadoId = Guid.NewGuid();
        var empregado = new Empregado
        {
            Id = empregadoId,
            Nome = "Usuário Teste",
            Cpf = "52998224725",
            PisPasep = "12345678901",
            CnpjEmpregador = "12345678000195",
            Latitude = -23.550520,
            Longitude = -46.633308,
            CercaVirtual = 150
        };

        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake();
        var service = new MarcacaoService(
            marcacaoRepository,
            empregadoRepository,
            new PontoRegistroServiceFake());

        var marcacao = new Marcacao
        {
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Entrada,
            Latitude = -23.550520,
            Longitude = -46.633308
        };

        var registrada = await service.RegistrarAsync(marcacao);

        Assert.NotEqual(Guid.Empty, registrada.Id);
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
        public List<Marcacao> Marcacoes { get; } = [];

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
        public Task<DateTime> RegistrarAsync(Empregado empregado, Marcacao marcacao, CancellationToken cancellationToken = default) =>
            Task.FromResult(DateTime.Now);
    }
}

