using RegistrarPonto.Api.Application.DTOs.Empregados;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Application.Services;
using RegistrarPonto.Api.Domain.Entities;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class EmpregadoServiceTests
{
    private const string Cpf = "12345678901";
    private const string PisPasep = "12345678901";
    private const string Cnpj = "12345678000199";
    private const string Nome = "JOAO SILVA";
    private const double Latitude = -23.550520;
    private const double Longitude = -46.633308;
    private const int CercaVirtual = 150;
    private static readonly Guid EmpregadoId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid DeviceId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");

    [Fact]
    public async Task AtivarAsync_cria_empregado_com_id_do_app()
    {
        var repository = new FakeEmpregadoRepository();
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token-teste"));

        var resposta = await AtivarPadraoAsync(service);

        Assert.Equal(EmpregadoId, resposta.EmpregadoId);
        Assert.Equal("token-teste", resposta.Token);
        Assert.Single(repository.Empregados);
        var empregado = repository.Empregados[0];
        Assert.Equal(EmpregadoId, empregado.Id);
        Assert.Equal(Nome, empregado.Nome);
        Assert.Equal(PisPasep, empregado.PisPasep);
        Assert.Equal(Latitude, empregado.Latitude);
        Assert.Equal(Longitude, empregado.Longitude);
        Assert.Equal(CercaVirtual, empregado.CercaVirtual);
    }

    [Fact]
    public async Task AtivarAsync_aceita_cpf_como_documento_do_empregador()
    {
        const string cpfEmpregador = "52998224725";
        var repository = new FakeEmpregadoRepository();
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token-cpf"));
        var request = CriarRequestAtivacao();
        request.Cnpj = cpfEmpregador;

        var resposta = await service.AtivarAsync(request);

        Assert.Equal(EmpregadoId, resposta.EmpregadoId);
        Assert.Equal(cpfEmpregador, repository.Empregados[0].CnpjEmpregador);
    }

    [Fact]
    public async Task AtivarAsync_e_idempotente_quando_mesmo_id_e_dados_sao_reenviados()
    {
        var repository = new FakeEmpregadoRepository(CriarEmpregadoAtivo());
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token-idempotente"));

        var resposta = await AtivarPadraoAsync(service);

        Assert.Equal(EmpregadoId, resposta.EmpregadoId);
        Assert.Equal("Usuário já estava ativado.", resposta.Mensagem);
        Assert.Single(repository.Empregados);
    }

    [Fact]
    public async Task AtivarAsync_atualiza_perfil_quando_mesmo_id_tem_device_diferente()
    {
        var repository = new FakeEmpregadoRepository(CriarEmpregadoAtivo());
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token-atualizado"));
        var novoDeviceId = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901");

        var resposta = await service.AtivarAsync(CriarRequestAtivacao(deviceId: novoDeviceId));

        Assert.Equal(EmpregadoId, resposta.EmpregadoId);
        Assert.Equal("Perfil atualizado na API.", resposta.Mensagem);
        Assert.Equal("token-atualizado", resposta.Token);
        Assert.Equal(novoDeviceId, repository.Empregados[0].DeviceId);
    }

    [Fact]
    public async Task AtivarAsync_lanca_quando_id_existe_com_identidade_diferente()
    {
        var repository = new FakeEmpregadoRepository(CriarEmpregadoAtivo());
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token"));

        var request = CriarRequestAtivacao();
        request.Cpf = "52998224725";

        await Assert.ThrowsAsync<IdentificadorConflitanteException>(() => service.AtivarAsync(request));

        Assert.Single(repository.Empregados);
        Assert.Equal(Cpf, repository.Empregados[0].Cpf);
    }

    [Fact]
    public async Task AtivarAsync_lanca_quando_cpf_cnpj_ja_existe_com_outro_id()
    {
        var repository = new FakeEmpregadoRepository(new Empregado
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Nome = Nome,
            Cpf = Cpf,
            PisPasep = PisPasep,
            CnpjEmpregador = Cnpj,
            DeviceId = DeviceId
        });
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token"));

        await Assert.ThrowsAsync<EmpregadoJaCadastradoException>(() => AtivarPadraoAsync(service));

        Assert.Single(repository.Empregados);
        Assert.Equal(Guid.Parse("22222222-2222-2222-2222-222222222222"), repository.Empregados[0].Id);
    }

    [Fact]
    public async Task AtivarAsync_lanca_quando_empregado_excluido_possui_mesmo_id()
    {
        var empregadoExcluido = CriarEmpregadoAtivo();
        empregadoExcluido.FlagExclusao = true;
        var repository = new FakeEmpregadoRepository(empregadoExcluido);
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token"));

        await Assert.ThrowsAsync<EmpregadoJaCadastradoException>(() => AtivarPadraoAsync(service));

        Assert.True(repository.Empregados[0].FlagExclusao);
    }

    private static Empregado CriarEmpregadoAtivo() =>
        new()
        {
            Id = EmpregadoId,
            Nome = Nome,
            Cpf = Cpf,
            PisPasep = PisPasep,
            CnpjEmpregador = Cnpj,
            Latitude = Latitude,
            Longitude = Longitude,
            CercaVirtual = CercaVirtual,
            DeviceId = DeviceId
        };

    private static AtivarEmpregadoRequest CriarRequestAtivacao(Guid? deviceId = null) =>
        new()
        {
            Id = EmpregadoId,
            Nome = Nome,
            Cpf = Cpf,
            PisPasep = PisPasep,
            Cnpj = Cnpj,
            Latitude = Latitude,
            Longitude = Longitude,
            CercaVirtual = CercaVirtual,
            DeviceId = deviceId ?? DeviceId
        };

    private static Task<AtivarEmpregadoResponse> AtivarPadraoAsync(EmpregadoService service) =>
        service.AtivarAsync(CriarRequestAtivacao());

    [Fact]
    public async Task RenovarTokenAsync_retorna_novo_token_quando_credenciais_validas()
    {
        var repository = new FakeEmpregadoRepository(new Empregado
        {
            Id = EmpregadoId,
            Cpf = Cpf,
            CnpjEmpregador = Cnpj,
            DeviceId = DeviceId
        });
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token-renovado"));

        var resposta = await service.RenovarTokenAsync(new RenovarTokenRequest
        {
            Cpf = Cpf,
            Cnpj = Cnpj,
            DeviceId = DeviceId
        });

        Assert.Equal(EmpregadoId, resposta.EmpregadoId);
        Assert.Equal("token-renovado", resposta.Token);
    }

    [Fact]
    public async Task RenovarTokenAsync_lanca_quando_credenciais_invalidas()
    {
        var repository = new FakeEmpregadoRepository();
        var service = new EmpregadoService(
            repository,
            new FakeGeradorTokenJwt((_, _, _) => "token"));

        await Assert.ThrowsAsync<CredenciaisInvalidasException>(() => service.RenovarTokenAsync(
            new RenovarTokenRequest
            {
                Cpf = Cpf,
                Cnpj = Cnpj,
                DeviceId = DeviceId
            }));

        Assert.Empty(repository.Empregados);
    }

    [Fact]
    public async Task ListarPorCnpjAsync_retorna_nome_e_cpf()
    {
        var repository = new FakeEmpregadoRepository(new Empregado
        {
            Id = EmpregadoId,
            Nome = "João",
            Cpf = Cpf,
            CnpjEmpregador = Cnpj
        });
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token"));

        var empregados = await service.ListarPorCnpjAsync(Cnpj);

        var empregado = Assert.Single(empregados);
        Assert.Equal("João", empregado.NomeEmpregado);
        Assert.Equal(Cpf, empregado.Cpf);
    }

    [Fact]
    public async Task ExcluirLogicamenteAsync_lanca_quando_empregado_nao_existe()
    {
        var repository = new FakeEmpregadoRepository();
        var service = new EmpregadoService(repository, new FakeGeradorTokenJwt((_, _, _) => "token"));

        await Assert.ThrowsAsync<EmpregadoNaoEncontradoException>(
            () => service.ExcluirLogicamenteAsync(Cnpj, Cpf));

        Assert.Empty(repository.Empregados);
    }

    private sealed class FakeGeradorTokenJwt(Func<string, string, Guid, string> gerarToken) : IGeradorTokenJwt
    {
        public string GerarToken(string cpf, string cnpj, Guid deviceId) =>
            gerarToken(cpf, cnpj, deviceId);
    }

    private sealed class FakeEmpregadoRepository : IEmpregadoRepository
    {
        public List<Empregado> Empregados { get; } = [];

        public FakeEmpregadoRepository(params Empregado[] empregados)
        {
            Empregados.AddRange(empregados);
        }

        public Task<Empregado?> ObterPorIdAsync(
            Guid id,
            bool incluirExcluidos = false,
            CancellationToken cancellationToken = default)
        {
            var empregado = Empregados.FirstOrDefault(u =>
                u.Id == id
                && (incluirExcluidos || !u.FlagExclusao));

            return Task.FromResult(empregado);
        }

        public Task<Empregado?> ObterPorCpfCnpjAsync(
            string cpf,
            string cnpj,
            bool incluirExcluidos = false,
            CancellationToken cancellationToken = default)
        {
            var empregado = Empregados.FirstOrDefault(u =>
                u.Cpf == cpf
                && u.CnpjEmpregador == cnpj
                && (incluirExcluidos || !u.FlagExclusao));

            return Task.FromResult(empregado);
        }

        public Task<Empregado?> ObterAtivoPorCredenciaisAsync(
            string cpf,
            string cnpj,
            Guid deviceId,
            CancellationToken cancellationToken = default)
        {
            var empregado = Empregados.FirstOrDefault(u =>
                u.Cpf == cpf
                && u.CnpjEmpregador == cnpj
                && u.DeviceId == deviceId
                && !u.FlagExclusao);

            return Task.FromResult(empregado);
        }

        public Task<List<Empregado>> ListarAtivosPorCnpjAsync(
            string cnpj,
            CancellationToken cancellationToken = default)
        {
            List<Empregado> ativos = Empregados
                .Where(u => u.CnpjEmpregador == cnpj && !u.FlagExclusao)
                .ToList();

            return Task.FromResult(ativos);
        }

        public Task InserirAsync(Empregado empregado, CancellationToken cancellationToken = default)
        {
            Empregados.Add(empregado);
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(Empregado empregado, CancellationToken cancellationToken = default)
        {
            var indice = Empregados.FindIndex(u => u.Id == empregado.Id);
            if (indice >= 0)
            {
                Empregados[indice] = empregado;
            }

            return Task.CompletedTask;
        }

        public Task ExcluirLogicamenteAsync(
            Guid id,
            DateTime dataExclusao,
            CancellationToken cancellationToken = default)
        {
            var empregado = Empregados.First(u => u.Id == id);
            empregado.FlagExclusao = true;
            empregado.DataExclusao = dataExclusao;
            return Task.CompletedTask;
        }
    }
}
