using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Services;
using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Tests.Fakes;

internal sealed class EmpregadoRepositoryFake : IEmpregadoRepository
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

internal sealed class MarcacaoRepositoryFake : IMarcacaoRepository
{
    public List<Marcacao> Marcacoes { get; } = [];

    public MarcacaoRepositoryFake()
    {
    }

    public MarcacaoRepositoryFake(params Marcacao[] marcacoes) => Marcacoes.AddRange(marcacoes);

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
            Marcacoes.Where(m => !m.SincronizadaComApi).OrderBy(m => m.DataMarcacao).ToList());
}

internal sealed class ConectividadeServiceFake : IConectividadeService
{
    public event EventHandler? ConectividadeAlterada;

    public bool PossuiInternetResult { get; init; } = true;

    public bool PossuiInternet() => PossuiInternetResult;
}

internal sealed class PontoRegistroServiceFake : IPontoRegistroService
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
            throw new HttpRequestException("Falha simulada de rede.");
        }

        return Task.FromResult(_dataServidor ?? DateTime.Now);
    }
}
