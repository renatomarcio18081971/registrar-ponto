using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Services;
using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Tests.Services;

public sealed class EmpregadoServiceIdentificadorTests
{
    [Fact]
    public async Task CadastrarAsync_atribui_id_quando_nao_informado()
    {
        var repository = new EmpregadoRepositoryFake();
        var service = new EmpregadoService(repository, new MarcacaoRepositoryFake(), new DeviceIdProviderFake());

        var cadastrado = await service.CadastrarAsync(CriarEmpregadoValido());

        Assert.NotEqual(Guid.Empty, cadastrado.Id);
        Assert.Equal(cadastrado.Id, repository.Empregados[0].Id);
    }

    [Fact]
    public async Task CadastrarAsync_preserva_id_informado_pelo_app()
    {
        var id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var repository = new EmpregadoRepositoryFake();
        var service = new EmpregadoService(repository, new MarcacaoRepositoryFake(), new DeviceIdProviderFake());
        var empregado = CriarEmpregadoValido();
        empregado.Id = id;

        var cadastrado = await service.CadastrarAsync(empregado);

        Assert.Equal(id, cadastrado.Id);
    }

    private static Empregado CriarEmpregadoValido() => new()
    {
        Nome = "João Silva",
        Cpf = "52998224725",
        PisPasep = "12345678901",
        CnpjEmpregador = "12345678000195",
        CercaVirtual = 100
    };

    private sealed class DeviceIdProviderFake : IDeviceIdProvider
    {
        public Guid ObterOuCriarDeviceId() => Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
    }

    private sealed class MarcacaoRepositoryFake : IMarcacaoRepository
    {
        public Task AdicionarAsync(Marcacao marcacao) => Task.CompletedTask;
        public Task AtualizarAsync(Marcacao marcacao) => Task.CompletedTask;
        public Task RemoverAsync(Guid id) => Task.CompletedTask;
        public Task<Marcacao?> ObterPorIdAsync(Guid id) => Task.FromResult<Marcacao?>(null);
        public Task<IEnumerable<Marcacao>> ListarPorEmpregadoAsync(Guid empregadoId) => Task.FromResult(Enumerable.Empty<Marcacao>());
        public Task<Marcacao?> ObterUltimaMarcacaoDoDiaAsync(Guid empregadoId, DateTime dataReferencia, Guid marcacaoIdIgnorar = default) =>
            Task.FromResult<Marcacao?>(null);
        public Task<IEnumerable<Marcacao>> ListarPorEmpregadoEPeriodoAsync(Guid empregadoId, DateTime dataInicio, DateTime dataFim) => Task.FromResult(Enumerable.Empty<Marcacao>());
        public Task<IReadOnlyList<Marcacao>> ListarPendentesSincronizacaoAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Marcacao>>([]);
    }

    private sealed class EmpregadoRepositoryFake : IEmpregadoRepository
    {
        public List<Empregado> Empregados { get; } = [];

        public Task AdicionarAsync(Empregado empregado)
        {
            Empregados.Add(empregado);
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(Empregado empregado) => Task.CompletedTask;
        public Task RemoverAsync(Guid id) => Task.CompletedTask;
        public Task<Empregado?> ObterPorIdAsync(Guid id) => Task.FromResult<Empregado?>(null);
        public Task<IEnumerable<Empregado>> ListarTodosAsync() => Task.FromResult(Empregados.AsEnumerable());
    }
}

