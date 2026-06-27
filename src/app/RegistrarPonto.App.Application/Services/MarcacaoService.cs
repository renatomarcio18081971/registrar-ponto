using System.Globalization;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Models;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Domain.Enums;

namespace RegistrarPonto.Application.Services;

/// <summary>
/// Regras de negócio para registro e consulta de marcações de ponto.
/// </summary>
public sealed class MarcacaoService(
    IMarcacaoRepository marcacaoRepository,
    IEmpregadoRepository empregadoRepository,
    IPontoRegistroService pontoRegistroService)
{
    private static readonly HashSet<TipoMarcacao> TiposValidos =
    [
        TipoMarcacao.Entrada,
        TipoMarcacao.Saida,
        TipoMarcacao.VoltaAlmoco,
        TipoMarcacao.SaidaFinal
    ];

    /// <summary>
    /// Registra uma nova marcação de ponto após validar tipo e existência do empregado.
    /// </summary>
    public async Task<Marcacao> RegistrarAsync(Marcacao marcacao)
    {
        ArgumentNullException.ThrowIfNull(marcacao);

        marcacao.DataMarcacao = marcacao.DataMarcacao == default ? DateTime.Now : marcacao.DataMarcacao;
        marcacao.Id = IdentificadorValidator.GarantirId(marcacao.Id);
        IdentificadorValidator.ValidarIdInformado(marcacao.Id);

        await ValidarMarcacaoAsync(marcacao);

        await marcacaoRepository.AdicionarAsync(marcacao);
        return marcacao;
    }

    /// <summary>
    /// Valida localmente, persiste a marcação e deixa a sincronização com a API para o serviço dedicado.
    /// </summary>
    public async Task<MarcacaoRegistroResult> RegistrarComSincronizacaoAsync(Marcacao marcacao)
    {
        ArgumentNullException.ThrowIfNull(marcacao);

        marcacao.DataMarcacao = marcacao.DataMarcacao == default ? DateTime.Now : marcacao.DataMarcacao;
        marcacao.Id = IdentificadorValidator.GarantirId(marcacao.Id);
        IdentificadorValidator.ValidarIdInformado(marcacao.Id);

        await ValidarMarcacaoAsync(marcacao);

        marcacao.SincronizadaComApi = false;
        await marcacaoRepository.AdicionarAsync(marcacao);

        return new MarcacaoRegistroResult
        {
            Marcacao = marcacao,
            SincronizadaOnline = false
        };
    }

    /// <summary>
    /// Valida localmente, registra na API e persiste a marcação com a data/hora original do registro.
    /// </summary>
    public async Task<Marcacao> RegistrarComIntegracaoApiAsync(Marcacao marcacao)
    {
        ArgumentNullException.ThrowIfNull(marcacao);

        marcacao.DataMarcacao = marcacao.DataMarcacao == default ? DateTime.Now : marcacao.DataMarcacao;
        marcacao.Id = IdentificadorValidator.GarantirId(marcacao.Id);
        IdentificadorValidator.ValidarIdInformado(marcacao.Id);

        await ValidarMarcacaoAsync(marcacao);

        var empregado = await empregadoRepository.ObterPorIdAsync(marcacao.EmpregadoId)
            ?? throw new InvalidOperationException("Usuário não encontrado. Cadastre o empregado antes de registrar o ponto.");

        await pontoRegistroService.RegistrarAsync(empregado, marcacao);

        await marcacaoRepository.AdicionarAsync(marcacao);
        return marcacao;
    }

    /// <summary>
    /// Atualiza uma marcação existente.
    /// </summary>
    public async Task AtualizarAsync(Marcacao marcacao)
    {
        ArgumentNullException.ThrowIfNull(marcacao);
        IdentificadorValidator.ValidarIdInformado(marcacao.Id);

        await ValidarMarcacaoAsync(marcacao);

        _ = await marcacaoRepository.ObterPorIdAsync(marcacao.Id)
            ?? throw new InvalidOperationException("Marcação não encontrada para atualização.");

        await marcacaoRepository.AtualizarAsync(marcacao);
    }

    /// <summary>
    /// Remove uma marcação pelo identificador.
    /// </summary>
    public async Task RemoverAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Identificador da marcação é obrigatório.", nameof(id));
        }

        _ = await marcacaoRepository.ObterPorIdAsync(id)
            ?? throw new InvalidOperationException("Marcação não encontrada para remoção.");

        await marcacaoRepository.RemoverAsync(id);
    }

    /// <summary>
    /// Obtém uma marcação pelo identificador.
    /// </summary>
    public Task<Marcacao?> ObterPorIdAsync(Guid id) =>
        marcacaoRepository.ObterPorIdAsync(id);

    /// <summary>
    /// Lista todas as marcações de um empregado.
    /// </summary>
    public Task<IEnumerable<Marcacao>> ListarPorEmpregadoAsync(Guid empregadoId)
    {
        if (empregadoId == Guid.Empty)
        {
            throw new ArgumentException("Identificador do empregado é obrigatório.", nameof(empregadoId));
        }

        return marcacaoRepository.ListarPorEmpregadoAsync(empregadoId);
    }

    /// <summary>
    /// Lista o resumo diário das marcações de um empregado no período informado, da data mais recente para a mais antiga.
    /// </summary>
    public async Task<IReadOnlyList<MarcacaoDiaResumo>> ListarResumoPorPeriodoAsync(
        Guid empregadoId,
        DateTime dataInicio,
        DateTime dataFim)
    {
        if (empregadoId == Guid.Empty)
        {
            throw new ArgumentException("Identificador do empregado é obrigatório.", nameof(empregadoId));
        }

        if (dataInicio.Date > dataFim.Date)
        {
            throw new ArgumentException("A data início não pode ser maior que a data fim.", nameof(dataInicio));
        }

        var marcacoes = await marcacaoRepository.ListarPorEmpregadoEPeriodoAsync(empregadoId, dataInicio, dataFim);
        return AgruparMarcacoesPorDia(marcacoes);
    }

    /// <summary>
    /// Agrupa marcações por dia e verifica se os quatro tipos obrigatórios foram registrados.
    /// </summary>
    private static IReadOnlyList<MarcacaoDiaResumo> AgruparMarcacoesPorDia(IEnumerable<Marcacao> marcacoes)
    {
        var tiposObrigatorios = new[]
        {
            TipoMarcacao.Entrada,
            TipoMarcacao.Saida,
            TipoMarcacao.VoltaAlmoco,
            TipoMarcacao.SaidaFinal
        };

        return marcacoes
            .GroupBy(m => m.DataMarcacao.Date)
            .Select(grupo =>
            {
                var marcacoesDoDia = grupo
                    .GroupBy(m => m.Tipo)
                    .ToDictionary(
                        item => item.Key,
                        item => item.OrderByDescending(m => m.DataMarcacao).First());

                var completa = tiposObrigatorios.All(tipo => marcacoesDoDia.ContainsKey(tipo));

                return new MarcacaoDiaResumo
                {
                    Data = grupo.Key,
                    MarcacaoCompleta = completa,
                    Entrada = ObterHorario(marcacoesDoDia, TipoMarcacao.Entrada),
                    SaidaAlmoco = ObterHorario(marcacoesDoDia, TipoMarcacao.Saida),
                    VoltaAlmoco = ObterHorario(marcacoesDoDia, TipoMarcacao.VoltaAlmoco),
                    SaidaFimDia = ObterHorario(marcacoesDoDia, TipoMarcacao.SaidaFinal)
                };
            })
            .OrderByDescending(resumo => resumo.Data)
            .ToList();
    }

    /// <summary>
    /// Obtém o horário formatado da marcação do tipo informado ou traço quando ausente.
    /// </summary>
    private static string ObterHorario(IReadOnlyDictionary<TipoMarcacao, Marcacao> marcacoesDoDia, TipoMarcacao tipo) =>
        marcacoesDoDia.TryGetValue(tipo, out var marcacao)
            ? marcacao.DataMarcacao.ToString("HH:mm", CultureInfo.InvariantCulture)
            : "—";

    private async Task ValidarMarcacaoAsync(Marcacao marcacao)
    {
        ArgumentNullException.ThrowIfNull(marcacao);

        if (marcacao.EmpregadoId == Guid.Empty)
        {
            throw new ArgumentException("Usuário é obrigatório para registrar o ponto.", nameof(marcacao));
        }

        if (!TiposValidos.Contains(marcacao.Tipo))
        {
            throw new ArgumentException("Tipo de marcação inválido.", nameof(marcacao));
        }

        var empregado = await empregadoRepository.ObterPorIdAsync(marcacao.EmpregadoId)
            ?? throw new InvalidOperationException("Usuário não encontrado. Cadastre o empregado antes de registrar o ponto.");

        var marcacoes = (await marcacaoRepository.ListarPorEmpregadoAsync(marcacao.EmpregadoId)).ToList();

        IntervaloMarcacaoValidator.Validar(marcacao.DataMarcacao, marcacoes, marcacao.Id);
        ValidarCercaVirtual(empregado, marcacao.Latitude, marcacao.Longitude, marcacao.PrecisaoLocalizacaoMetros);
    }

    /// <summary>
    /// Valida se a localização da marcação está dentro da cerca virtual do empregado.
    /// Esta é a primeira regra de negócio aplicada ao registrar o ponto.
    /// </summary>
    private static void ValidarCercaVirtual(
        Empregado empregado,
        double latitudeAtual,
        double longitudeAtual,
        double? precisaoGpsMetros = null)
    {
        if (CercaVirtualValidator.EstaDentroDaCerca(empregado, latitudeAtual, longitudeAtual, precisaoGpsMetros))
        {
            return;
        }

        throw new CercaVirtualInvalidaException();
    }
}

