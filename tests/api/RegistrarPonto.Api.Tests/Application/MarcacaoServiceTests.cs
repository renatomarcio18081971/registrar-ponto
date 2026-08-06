using RegistrarPonto.Api.Application.DTOs.Marcacoes;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Application.Services;
using RegistrarPonto.Api.Domain.Entities;
using RegistrarPonto.Api.Domain.Enums;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class MarcacaoServiceTests
{
    private const string Cpf = "12345678901";
    private const string Cnpj = "12345678000199";
    private static readonly Guid MarcacaoId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    [Fact]
    public async Task ListarPorCpfCnpjAsync_agrupa_horarios_por_dia()
    {
        var empregadoId = Guid.NewGuid();
        var dia = new DateTime(2026, 6, 23, 0, 0, 0, DateTimeKind.Utc);

        var empregadoRepository = new FakeEmpregadoRepository(new Empregado
        {
            Id = empregadoId,
            Cpf = Cpf,
            CnpjEmpregador = Cnpj
        });

        var marcacaoRepository = new FakeMarcacaoRepository(
            CriarMarcacao(empregadoId, dia.AddHours(8), TipoMarcacao.Entrada),
            CriarMarcacao(empregadoId, dia.AddHours(12), TipoMarcacao.Saida));

        var service = new MarcacaoService(empregadoRepository, marcacaoRepository);

        var marcacoes = await service.ListarPorCpfCnpjAsync(Cpf, Cnpj);

        var diaDto = Assert.Single(marcacoes);
        Assert.Equal("23/06/2026", diaDto.Data);
        Assert.Equal("Incompleta", diaDto.TipoMarcacao);
        Assert.Equal("08:00", diaDto.Entrada);
        Assert.Equal("12:00", diaDto.SaidaAlmoco);
    }

    [Fact]
    public async Task RegistrarAsync_persiste_marcacao_com_data_informada_pelo_app()
    {
        var empregadoId = Guid.NewGuid();
        var dataMarcacao = new DateTime(2026, 6, 23, 10, 0, 0, DateTimeKind.Unspecified);

        var empregadoRepository = new FakeEmpregadoRepository(new Empregado
        {
            Id = empregadoId,
            Cpf = Cpf,
            CnpjEmpregador = Cnpj
        });
        var marcacaoRepository = new FakeMarcacaoRepository(DateTime.UtcNow);
        var service = new MarcacaoService(empregadoRepository, marcacaoRepository);

        var resposta = await service.RegistrarAsync(CriarRequest(MarcacaoId, dataMarcacao), Cpf, Cnpj);

        Assert.Equal(MarcacaoId, resposta.MarcacaoId);
        Assert.Single(marcacaoRepository.Marcacoes);
        Assert.Equal(MarcacaoId, marcacaoRepository.Marcacoes[0].Id);
        Assert.Equal(dataMarcacao, resposta.DataMarcacao);
        Assert.Equal(dataMarcacao, marcacaoRepository.Marcacoes[0].DataMarcacao);
    }

    [Fact]
    public async Task RegistrarAsync_usa_data_do_servidor_quando_data_nao_for_informada()
    {
        var empregadoId = Guid.NewGuid();
        var dataServidor = new DateTime(2026, 6, 23, 9, 15, 0, DateTimeKind.Utc);

        var empregadoRepository = new FakeEmpregadoRepository(new Empregado
        {
            Id = empregadoId,
            Cpf = Cpf,
            CnpjEmpregador = Cnpj
        });
        var marcacaoRepository = new FakeMarcacaoRepository(dataServidor);
        var service = new MarcacaoService(empregadoRepository, marcacaoRepository);

        var resposta = await service.RegistrarAsync(CriarRequest(MarcacaoId), Cpf, Cnpj);

        Assert.Equal(MarcacaoId, resposta.MarcacaoId);
        Assert.Equal(dataServidor, resposta.DataMarcacao);
    }

    [Fact]
    public async Task RegistrarAsync_e_idempotente_quando_mesmo_id_e_dados_sao_reenviados()
    {
        var empregadoId = Guid.NewGuid();
        var dataServidor = new DateTime(2026, 6, 23, 9, 15, 0, DateTimeKind.Utc);
        var request = CriarRequest(MarcacaoId);

        var empregadoRepository = new FakeEmpregadoRepository(new Empregado
        {
            Id = empregadoId,
            Cpf = Cpf,
            CnpjEmpregador = Cnpj
        });
        var marcacaoRepository = new FakeMarcacaoRepository(dataServidor);
        marcacaoRepository.Marcacoes.Add(new Marcacao
        {
            Id = MarcacaoId,
            EmpregadoId = empregadoId,
            Tipo = request.TipoMarcacao,
            DataMarcacao = dataServidor,
            Latitude = request.DadosMarcacao.Latitude,
            Longitude = request.DadosMarcacao.Longitude
        });

        var service = new MarcacaoService(empregadoRepository, marcacaoRepository);

        var resposta = await service.RegistrarAsync(request, Cpf, Cnpj);

        Assert.Equal(MarcacaoId, resposta.MarcacaoId);
        Assert.Equal("Marcação já estava registrada.", resposta.Mensagem);
        Assert.Single(marcacaoRepository.Marcacoes);
    }

    [Fact]
    public async Task RegistrarAsync_reativa_marcacao_excluida_logicamente()
    {
        var empregadoId = Guid.NewGuid();
        var empregadoRepository = new FakeEmpregadoRepository(new Empregado
        {
            Id = empregadoId,
            Cpf = Cpf,
            CnpjEmpregador = Cnpj
        });
        var marcacaoRepository = new FakeMarcacaoRepository(DateTime.UtcNow);
        marcacaoRepository.Marcacoes.Add(new Marcacao
        {
            Id = MarcacaoId,
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Entrada,
            Latitude = -23.5,
            Longitude = -46.6,
            FlagExclusao = true
        });

        var service = new MarcacaoService(empregadoRepository, marcacaoRepository);
        var resposta = await service.RegistrarAsync(CriarRequest(MarcacaoId), Cpf, Cnpj);

        Assert.Equal(MarcacaoId, resposta.MarcacaoId);
        Assert.Equal("Marcação reativada com sucesso.", resposta.Mensagem);
        Assert.False(marcacaoRepository.Marcacoes[0].FlagExclusao);
    }

    [Fact]
    public async Task RegistrarAsync_lanca_quando_id_existe_com_dados_diferentes()
    {
        var empregadoId = Guid.NewGuid();
        var empregadoRepository = new FakeEmpregadoRepository(new Empregado
        {
            Id = empregadoId,
            Cpf = Cpf,
            CnpjEmpregador = Cnpj
        });
        var marcacaoRepository = new FakeMarcacaoRepository(DateTime.UtcNow);
        marcacaoRepository.Marcacoes.Add(new Marcacao
        {
            Id = MarcacaoId,
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.SaidaFinal
        });

        var service = new MarcacaoService(empregadoRepository, marcacaoRepository);

        await Assert.ThrowsAsync<IdentificadorConflitanteException>(
            () => service.RegistrarAsync(CriarRequest(MarcacaoId), Cpf, Cnpj));

        Assert.Single(marcacaoRepository.Marcacoes);
        Assert.Equal(TipoMarcacao.SaidaFinal, marcacaoRepository.Marcacoes[0].Tipo);
    }

    [Fact]
    public async Task RegistrarAsync_lanca_quando_empregado_nao_existe()
    {
        var marcacaoRepository = new FakeMarcacaoRepository(DateTime.UtcNow);
        var service = new MarcacaoService(
            new FakeEmpregadoRepository(),
            marcacaoRepository);

        await Assert.ThrowsAsync<EmpregadoNaoEncontradoException>(
            () => service.RegistrarAsync(CriarRequest(MarcacaoId), Cpf, Cnpj));

        Assert.Empty(marcacaoRepository.Marcacoes);
    }

    private static RegistrarMarcacaoRequest CriarRequest(Guid id, DateTime? dataMarcacao = null) => new()
    {
        Id = id,
        TipoMarcacao = TipoMarcacao.Entrada,
        DataMarcacao = dataMarcacao,
        DadosMarcacao = new DadosMarcacaoDto
        {
            Latitude = -23.5,
            Longitude = -46.6
        }
    };

    private static Marcacao CriarMarcacao(Guid empregadoId, DateTime data, TipoMarcacao tipo) => new()
    {
        Id = Guid.NewGuid(),
        EmpregadoId = empregadoId,
        DataMarcacao = data,
        Tipo = tipo
    };

    private sealed class FakeEmpregadoRepository : IEmpregadoRepository
    {
        private readonly List<Empregado> _empregados;

        public FakeEmpregadoRepository(params Empregado[] empregados)
        {
            _empregados = empregados.ToList();
        }

        public Task<Empregado?> ObterPorIdAsync(
            Guid id,
            bool incluirExcluidos = false,
            CancellationToken cancellationToken = default)
            => Task.FromResult<Empregado?>(null);

        public Task<Empregado?> ObterPorCpfCnpjAsync(
            string cpf,
            string cnpj,
            bool incluirExcluidos = false,
            CancellationToken cancellationToken = default)
        {
            var empregado = _empregados.FirstOrDefault(u =>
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
            => Task.FromResult<Empregado?>(null);

        public Task<List<Empregado>> ListarAtivosPorCnpjAsync(
            string cnpj,
            CancellationToken cancellationToken = default)
            => Task.FromResult<List<Empregado>>([]);

        public Task InserirAsync(Empregado empregado, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task AtualizarAsync(Empregado empregado, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task ExcluirLogicamenteAsync(
            Guid id,
            DateTime dataExclusao,
            CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    private sealed class FakeMarcacaoRepository : IMarcacaoRepository
    {
        private readonly DateTime _dataServidor;

        public List<Marcacao> Marcacoes { get; } = [];

        public FakeMarcacaoRepository(DateTime dataServidor)
        {
            _dataServidor = dataServidor;
        }

        public FakeMarcacaoRepository(params Marcacao[] marcacoes)
        {
            _dataServidor = DateTime.UtcNow;
            Marcacoes.AddRange(marcacoes);
        }

        public Task<Marcacao?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var marcacao = Marcacoes.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(marcacao);
        }

        public Task<List<Marcacao>> ListarAtivasPorEmpregadoAsync(
            Guid empregadoId,
            CancellationToken cancellationToken = default)
        {
            List<Marcacao> marcacoes = Marcacoes
                .Where(m => m.EmpregadoId == empregadoId && !m.FlagExclusao)
                .ToList();

            return Task.FromResult(marcacoes);
        }

        public Task<Marcacao> InserirComDataServidorAsync(
            Marcacao marcacao,
            CancellationToken cancellationToken = default)
        {
            marcacao.DataMarcacao = marcacao.DataMarcacao == default ? _dataServidor : marcacao.DataMarcacao;
            marcacao.DataInclusao = _dataServidor;
            Marcacoes.Add(marcacao);
            return Task.FromResult(marcacao);
        }

        public Task<Marcacao> ReativarAsync(
            Guid id,
            Guid empregadoId,
            TipoMarcacao tipo,
            double latitude,
            double longitude,
            DateTime? dataMarcacao,
            CancellationToken cancellationToken = default)
        {
            var marcacao = Marcacoes.First(m => m.Id == id);
            marcacao.EmpregadoId = empregadoId;
            marcacao.Tipo = tipo;
            marcacao.Latitude = latitude;
            marcacao.Longitude = longitude;
            marcacao.DataMarcacao = dataMarcacao ?? _dataServidor;
            marcacao.FlagExclusao = false;
            marcacao.DataExclusao = null;
            return Task.FromResult(marcacao);
        }
    }
}

