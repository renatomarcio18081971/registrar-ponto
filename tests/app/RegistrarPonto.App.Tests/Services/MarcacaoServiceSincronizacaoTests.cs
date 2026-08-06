using System.Net;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Services;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Domain.Enums;

namespace RegistrarPonto.Tests.Services;

public class MarcacaoServiceSincronizacaoTests
{
    [Fact]
    public async Task RegistrarComSincronizacaoAsync_DeveSalvarOffline_QuandoSemInternet()
    {
        var empregado = CriarEmpregado();
        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake();

        var service = new MarcacaoService(
            marcacaoRepository,
            empregadoRepository,
            new PontoRegistroServiceFake());

        var resultado = await service.RegistrarComSincronizacaoAsync(CriarMarcacao(empregado.Id));

        Assert.False(resultado.SincronizadaOnline);
        Assert.False(resultado.Marcacao.SincronizadaComApi);
        Assert.Single(marcacaoRepository.Marcacoes);
    }

    [Fact]
    public async Task RegistrarComSincronizacaoAsync_DeveSalvarLocalmente_QuandoOnline()
    {
        var empregado = CriarEmpregado();
        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake();
        var dataMarcacao = new DateTime(2026, 6, 23, 10, 0, 0);

        var service = new MarcacaoService(
            marcacaoRepository,
            empregadoRepository,
            new PontoRegistroServiceFake(DateTime.UtcNow));

        var marcacao = CriarMarcacao(empregado.Id);
        marcacao.DataMarcacao = dataMarcacao;
        var resultado = await service.RegistrarComSincronizacaoAsync(marcacao);

        Assert.False(resultado.SincronizadaOnline);
        Assert.False(resultado.Marcacao.SincronizadaComApi);
        Assert.Equal(dataMarcacao, resultado.Marcacao.DataMarcacao);
        Assert.Single(marcacaoRepository.Marcacoes);
    }

    [Fact]
    public async Task RegistrarComSincronizacaoAsync_DeveSalvarLocalmente_QuandoFalhaDeRede()
    {
        var empregado = CriarEmpregado();
        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake();

        var service = new MarcacaoService(
            marcacaoRepository,
            empregadoRepository,
            new PontoRegistroServiceFake(falhaRede: true));

        var resultado = await service.RegistrarComSincronizacaoAsync(CriarMarcacao(empregado.Id));

        Assert.False(resultado.SincronizadaOnline);
        Assert.False(resultado.Marcacao.SincronizadaComApi);
        Assert.Single(marcacaoRepository.Marcacoes);
    }

    [Fact]
    public async Task SincronizarPendentesAsync_DeveMarcarComoSincronizada_AposEnvio()
    {
        var empregado = CriarEmpregado();
        var dataMarcacaoOriginal = new DateTime(2026, 6, 23, 10, 0, 0);
        var marcacaoPendente = CriarMarcacao(empregado.Id);
        marcacaoPendente.DataMarcacao = dataMarcacaoOriginal;
        marcacaoPendente.SincronizadaComApi = false;

        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake(marcacaoPendente);
        var dataServidor = new DateTime(2026, 6, 23, 17, 30, 0);

        var sincronizacao = new MarcacaoSincronizacaoService(
            marcacaoRepository,
            empregadoRepository,
            new PontoRegistroServiceFake(dataServidor),
            new ConectividadeServiceFake { PossuiInternetResult = true },
            new EmpregadoApiSincronizacaoServiceFake());

        var sincronizadas = await sincronizacao.SincronizarPendentesAsync();

        Assert.Equal(1, sincronizadas);
        Assert.True(marcacaoRepository.Marcacoes[0].SincronizadaComApi);
        Assert.Equal(dataMarcacaoOriginal, marcacaoRepository.Marcacoes[0].DataMarcacao);
    }

    [Fact]
    public async Task SincronizarPendentesAsync_NaoDeveEnviar_QuandoOffline()
    {
        var empregado = CriarEmpregado();
        var marcacaoPendente = CriarMarcacao(empregado.Id);
        marcacaoPendente.SincronizadaComApi = false;

        var marcacaoRepository = new MarcacaoRepositoryFake(marcacaoPendente);
        var sincronizacao = new MarcacaoSincronizacaoService(
            marcacaoRepository,
            new EmpregadoRepositoryFake(empregado),
            new PontoRegistroServiceFake(),
            new ConectividadeServiceFake { PossuiInternetResult = false },
            new EmpregadoApiSincronizacaoServiceFake());

        var sincronizadas = await sincronizacao.SincronizarPendentesAsync();

        Assert.Equal(0, sincronizadas);
        Assert.False(marcacaoRepository.Marcacoes[0].SincronizadaComApi);
    }

    [Fact]
    public async Task RegistrarComSincronizacaoAsync_NaoDeveEnviarParaApi_QuandoModoOfflineExclusivo()
    {
        var empregado = CriarEmpregado();
        empregado.ModoOfflineExclusivo = true;
        var empregadoRepository = new EmpregadoRepositoryFake(empregado);
        var marcacaoRepository = new MarcacaoRepositoryFake();
        var pontoRegistro = new PontoRegistroServiceFake(new DateTime(2026, 6, 23, 9, 0, 0));

        var service = new MarcacaoService(
            marcacaoRepository,
            empregadoRepository,
            pontoRegistro);

        var resultado = await service.RegistrarComSincronizacaoAsync(CriarMarcacao(empregado.Id));

        Assert.False(resultado.SincronizadaOnline);
        Assert.False(resultado.Marcacao.SincronizadaComApi);
    }

    [Fact]
    public async Task SincronizarPendentesAsync_NaoDeveEnviar_QuandoModoOfflineExclusivo()
    {
        var empregado = CriarEmpregado();
        empregado.ModoOfflineExclusivo = true;
        var marcacaoPendente = CriarMarcacao(empregado.Id);
        marcacaoPendente.SincronizadaComApi = false;

        var marcacaoRepository = new MarcacaoRepositoryFake(marcacaoPendente);
        var sincronizacao = new MarcacaoSincronizacaoService(
            marcacaoRepository,
            new EmpregadoRepositoryFake(empregado),
            new PontoRegistroServiceFake(new DateTime(2026, 6, 23, 12, 30, 0)),
            new ConectividadeServiceFake { PossuiInternetResult = true },
            new EmpregadoApiSincronizacaoServiceFake());

        var sincronizadas = await sincronizacao.SincronizarPendentesAsync();

        Assert.Equal(0, sincronizadas);
        Assert.False(marcacaoRepository.Marcacoes[0].SincronizadaComApi);
    }

    private static Empregado CriarEmpregado()
    {
        var empregadoId = Guid.NewGuid();
        return new Empregado
        {
            Id = empregadoId,
            Nome = "Usuário Teste",
            Cpf = "52998224725",
            PisPasep = "12345678901",
            CnpjEmpregador = "12345678000195",
            Latitude = -23.550520,
            Longitude = -46.633308,
            CercaVirtual = 500
        };
    }

    private static Marcacao CriarMarcacao(Guid empregadoId) =>
        new()
        {
            Id = IdentificadorValidator.GarantirId(Guid.Empty),
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Entrada,
            Latitude = -23.550520,
            Longitude = -46.633308
        };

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
        public MarcacaoRepositoryFake(params Marcacao[] marcacoes) =>
            Marcacoes = marcacoes.ToList();

        public List<Marcacao> Marcacoes { get; }

        public Task AdicionarAsync(Marcacao marcacao)
        {
            Marcacoes.Add(marcacao);
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(Marcacao marcacao)
        {
            var indice = Marcacoes.FindIndex(m => m.Id == marcacao.Id);
            if (indice >= 0)
            {
                Marcacoes[indice] = marcacao;
            }

            return Task.CompletedTask;
        }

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

        public Task<List<Marcacao>> ListarPendentesSincronizacaoAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<List<Marcacao>>(
                Marcacoes.Where(m => !m.SincronizadaComApi).OrderBy(m => m.DataMarcacao).ToList());
    }

    private sealed class EmpregadoApiSincronizacaoServiceFake : IEmpregadoApiSincronizacaoService
    {
        public Task GarantirEmpregadoNaApiAsync(CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class ConectividadeServiceFake : IConectividadeService
    {
        public event EventHandler? ConectividadeAlterada
        {
            add { }
            remove { }
        }

        public bool PossuiInternetResult { get; set; } = true;

        public bool PossuiRedeLocalParaApiResult { get; set; } = true;

        public bool PossuiInternet() => PossuiInternetResult;

        public bool PossuiRedeLocalParaApi() => PossuiRedeLocalParaApiResult;
    }

    private sealed class PontoRegistroServiceFake : IPontoRegistroService
    {
        private readonly DateTime? _dataServidor;
        private readonly bool _falhaRede;

        public PontoRegistroServiceFake(DateTime? dataServidor = null, bool falhaRede = false)
        {
            _dataServidor = dataServidor;
            _falhaRede = falhaRede;
        }

        public Task<DateTime> RegistrarAsync(
            Empregado empregado,
            Marcacao marcacao,
            CancellationToken cancellationToken = default)
        {
            if (_falhaRede)
            {
                throw new HttpRequestException("Falha de rede simulada.");
            }

            return Task.FromResult(_dataServidor ?? DateTime.Now);
        }
    }
}

