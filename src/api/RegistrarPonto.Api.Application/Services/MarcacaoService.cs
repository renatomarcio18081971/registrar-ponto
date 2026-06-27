using System.Globalization;
using RegistrarPonto.Api.Application.DTOs.Marcacoes;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Domain.Entities;
using RegistrarPonto.Api.Domain.Enums;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Services;

/// <summary>
/// Regras de negócio de marcações na camada Application.
/// </summary>
public sealed class MarcacaoService : IMarcacaoService
{
    private readonly IEmpregadoRepository _empregadoRepository;
    private readonly IMarcacaoRepository _marcacaoRepository;

    public MarcacaoService(IEmpregadoRepository empregadoRepository, IMarcacaoRepository marcacaoRepository)
    {
        _empregadoRepository = empregadoRepository;
        _marcacaoRepository = marcacaoRepository;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MarcacaoDiaDto>> ListarPorCpfCnpjAsync(
        string cpf,
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        var cpfNormalizado = NormalizarCpf(cpf);
        var cnpjNormalizado = NormalizarCnpj(cnpj);

        var empregado = await _empregadoRepository.ObterPorCpfCnpjAsync(
            cpfNormalizado,
            cnpjNormalizado,
            cancellationToken: cancellationToken)
            ?? throw new EmpregadoNaoEncontradoException(cpfNormalizado, cnpjNormalizado);

        var marcacoes = await _marcacaoRepository.ListarAtivasPorEmpregadoAsync(empregado.Id, cancellationToken);

        return marcacoes
            .GroupBy(m => m.DataMarcacao.Date)
            .OrderByDescending(g => g.Key)
            .Select(CriarMarcacaoDiaDto)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<RegistrarMarcacaoResponse> RegistrarAsync(
        RegistrarMarcacaoRequest request,
        string cpf,
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        var dados = request.DadosMarcacao;
        var cpfNormalizado = NormalizarCpf(cpf);
        var cnpjNormalizado = NormalizarCnpj(cnpj);

        var empregado = await _empregadoRepository.ObterPorCpfCnpjAsync(
            cpfNormalizado,
            cnpjNormalizado,
            cancellationToken: cancellationToken)
            ?? throw new EmpregadoNaoEncontradoException(cpfNormalizado, cnpjNormalizado);

        if (!Enum.IsDefined(typeof(TipoMarcacao), request.TipoMarcacao))
        {
            throw new DomainException("Tipo de marcação inválido.");
        }

        var marcacaoId = IdentificadorNormalizer.Normalizar(request.Id);

        var existentePorId = await _marcacaoRepository.ObterPorIdAsync(marcacaoId, cancellationToken);
        if (existentePorId is not null)
        {
            if (!MarcacaoCorresponde(existentePorId, empregado.Id, request))
            {
                throw new IdentificadorConflitanteException();
            }

            return new RegistrarMarcacaoResponse
            {
                MarcacaoId = existentePorId.Id,
                DataMarcacao = existentePorId.DataMarcacao,
                Mensagem = "Marcação já estava registrada."
            };
        }

        var marcacao = new Marcacao
        {
            Id = marcacaoId,
            EmpregadoId = empregado.Id,
            Tipo = request.TipoMarcacao,
            Latitude = dados.Latitude,
            Longitude = dados.Longitude,
            Observacao = string.Empty,
            DataInclusao = DateTime.UtcNow,
            FlagExclusao = false
        };

        if (request.DataMarcacao is { } dataMarcacaoInformada)
        {
            var dataMarcacaoNormalizada = MarcacaoDataMarcacaoHelper.Normalizar(dataMarcacaoInformada);
            ValidarDataMarcacaoInformada(dataMarcacaoNormalizada);
            marcacao.DataMarcacao = dataMarcacaoNormalizada;
        }

        var registrada = await _marcacaoRepository.InserirComDataServidorAsync(marcacao, cancellationToken);

        return new RegistrarMarcacaoResponse
        {
            MarcacaoId = registrada.Id,
            DataMarcacao = registrada.DataMarcacao,
            Mensagem = "Marcação registrada com sucesso."
        };
    }

    private static bool MarcacaoCorresponde(
        Marcacao marcacao,
        Guid empregadoId,
        RegistrarMarcacaoRequest request) =>
        marcacao.EmpregadoId == empregadoId
        && marcacao.Tipo == request.TipoMarcacao
        && marcacao.Latitude == request.DadosMarcacao.Latitude
        && marcacao.Longitude == request.DadosMarcacao.Longitude
        && DataMarcacaoCorresponde(marcacao.DataMarcacao, request.DataMarcacao)
        && !marcacao.FlagExclusao;

    private static bool DataMarcacaoCorresponde(DateTime dataExistente, DateTime? dataInformada)
    {
        if (dataInformada is null)
        {
            return true;
        }

        return MarcacaoDataMarcacaoHelper.Normalizar(dataExistente)
            == MarcacaoDataMarcacaoHelper.Normalizar(dataInformada.Value);
    }

    private static void ValidarDataMarcacaoInformada(DateTime dataMarcacao)
    {
        if (dataMarcacao == default)
        {
            throw new DomainException("Data/hora da marcação é inválida.");
        }

        var limiteFuturo = DateTime.Now.AddMinutes(5);
        if (dataMarcacao > limiteFuturo)
        {
            throw new DomainException("Data/hora da marcação não pode estar no futuro.");
        }
    }

    private static MarcacaoDiaDto CriarMarcacaoDiaDto(IGrouping<DateTime, Marcacao> grupoDia)
    {
        var entrada = ObterHorario(grupoDia, TipoMarcacao.Entrada);
        var saidaAlmoco = ObterHorario(grupoDia, TipoMarcacao.Saida);
        var retorno = ObterHorario(grupoDia, TipoMarcacao.VoltaAlmoco);
        var saida = ObterHorario(grupoDia, TipoMarcacao.SaidaFinal);

        var completa = !string.IsNullOrEmpty(entrada)
            && !string.IsNullOrEmpty(saidaAlmoco)
            && !string.IsNullOrEmpty(retorno)
            && !string.IsNullOrEmpty(saida);

        return new MarcacaoDiaDto
        {
            Data = grupoDia.Key.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            TipoMarcacao = completa ? "Completa" : "Incompleta",
            Entrada = entrada,
            SaidaAlmoco = saidaAlmoco,
            Retorno = retorno,
            Saida = saida
        };
    }

    private static string ObterHorario(IEnumerable<Marcacao> marcacoes, TipoMarcacao tipo)
    {
        var marcacao = marcacoes
            .Where(m => m.Tipo == tipo)
            .OrderByDescending(m => m.DataMarcacao)
            .FirstOrDefault();

        return marcacao is null
            ? string.Empty
            : marcacao.DataMarcacao.ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    private static string NormalizarCpf(string cpf)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(cpf);
        if (digitos.Length != 11)
        {
            throw new DomainException("CPF inválido.");
        }

        return digitos;
    }

    private static string NormalizarCnpj(string cnpj)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(cnpj);
        if (digitos.Length != 14)
        {
            throw new DomainException("CNPJ inválido.");
        }

        return digitos;
    }
}

