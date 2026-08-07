using RegistrarPonto.Api.Application.DTOs.Empregados;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Domain.Entities;
using RegistrarPonto.Api.Domain.Exceptions;

namespace RegistrarPonto.Api.Application.Services;

/// <summary>
/// Regras de negócio de empregados na camada Application.
/// </summary>
public sealed class EmpregadoService : IEmpregadoService
{
    private readonly IEmpregadoRepository _empregadoRepository;
    private readonly IGeradorTokenJwt _geradorTokenJwt;

    public EmpregadoService(
        IEmpregadoRepository empregadoRepository,
        IGeradorTokenJwt geradorTokenJwt)
    {
        _empregadoRepository = empregadoRepository;
        _geradorTokenJwt = geradorTokenJwt;
    }

    /// <inheritdoc />
    public async Task<AtivarEmpregadoResponse> AtivarAsync(
        AtivarEmpregadoRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var idNormalizado = IdentificadorNormalizer.Normalizar(request.Id.ToString());
        var nomeNormalizado = NormalizarNome(request.Nome);
        var cpfNormalizado = DocumentoValidator.NormalizarCpf(request.Cpf);
        var pisPasepNormalizado = NormalizarPisPasep(request.PisPasep);
        var cnpjNormalizado = DocumentoValidator.NormalizarDocumentoEmpregador(request.Cnpj);
        var deviceIdNormalizado = NormalizarDeviceId(request.DeviceId.ToString());
        var cercaVirtualNormalizada = NormalizarCercaVirtual(request.CercaVirtual);

        var existentePorId = await _empregadoRepository.ObterPorIdAsync(
            idNormalizado,
            incluirExcluidos: true,
            cancellationToken);

        if (existentePorId is not null)
        {
            var dadosAtivacao = new DadosAtivacaoEmpregado(
                nomeNormalizado,
                cpfNormalizado,
                pisPasepNormalizado,
                cnpjNormalizado,
                request.Latitude,
                request.Longitude,
                cercaVirtualNormalizada,
                deviceIdNormalizado);

            if (IdentidadeConflita(existentePorId, dadosAtivacao))
            {
                throw new IdentificadorConflitanteException();
            }

            if (existentePorId.FlagExclusao)
            {
                throw new EmpregadoJaCadastradoException(cpfNormalizado, cnpjNormalizado);
            }

            if (!EmpregadoCorresponde(existentePorId, dadosAtivacao))
            {
                AtualizarEmpregado(existentePorId, dadosAtivacao);
                await _empregadoRepository.AtualizarAsync(existentePorId, cancellationToken);

                return CriarRespostaAtivacao(
                    existentePorId.Id,
                    "Perfil atualizado na API.",
                    dadosAtivacao);
            }

            return CriarRespostaAtivacao(
                existentePorId.Id,
                "Usuário já estava ativado.",
                dadosAtivacao);
        }

        var existentePorDocumentos = await _empregadoRepository.ObterPorCpfCnpjAsync(
            cpfNormalizado,
            cnpjNormalizado,
            incluirExcluidos: true,
            cancellationToken);

        if (existentePorDocumentos is not null)
        {
            throw new EmpregadoJaCadastradoException(cpfNormalizado, cnpjNormalizado);
        }

        var agora = DateTime.UtcNow;
        var dadosNovoEmpregado = new DadosAtivacaoEmpregado(
            nomeNormalizado,
            cpfNormalizado,
            pisPasepNormalizado,
            cnpjNormalizado,
            request.Latitude,
            request.Longitude,
            cercaVirtualNormalizada,
            deviceIdNormalizado);

        var empregado = new Empregado
        {
            Id = idNormalizado,
            Nome = dadosNovoEmpregado.Nome,
            Cpf = dadosNovoEmpregado.Cpf,
            PisPasep = dadosNovoEmpregado.PisPasep,
            CnpjEmpregador = dadosNovoEmpregado.Cnpj,
            Latitude = dadosNovoEmpregado.Latitude,
            Longitude = dadosNovoEmpregado.Longitude,
            CercaVirtual = dadosNovoEmpregado.CercaVirtual,
            DeviceId = dadosNovoEmpregado.DeviceId,
            DataCadastro = agora,
            DataInclusao = agora,
            FlagExclusao = false
        };

        await _empregadoRepository.InserirAsync(empregado, cancellationToken);

        return CriarRespostaAtivacao(
            empregado.Id,
            "Usuário ativado com sucesso.",
            dadosNovoEmpregado);
    }

    /// <inheritdoc />
    public async Task<RenovarTokenResponse> RenovarTokenAsync(
        RenovarTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var cpfNormalizado = DocumentoValidator.NormalizarCpf(request.Cpf);
        var cnpjNormalizado = DocumentoValidator.NormalizarDocumentoEmpregador(request.Cnpj);
        var deviceIdNormalizado = NormalizarDeviceId(request.DeviceId.ToString());

        var empregado = await _empregadoRepository.ObterAtivoPorCredenciaisAsync(
            cpfNormalizado,
            cnpjNormalizado,
            deviceIdNormalizado,
            cancellationToken)
            ?? throw new CredenciaisInvalidasException();

        return new RenovarTokenResponse
        {
            EmpregadoId = empregado.Id,
            Mensagem = "Token renovado com sucesso.",
            Token = _geradorTokenJwt.GerarToken(cpfNormalizado, cnpjNormalizado, deviceIdNormalizado)
        };
    }

    /// <inheritdoc />
    public async Task<List<EmpregadoResumoDto>> ListarPorCnpjAsync(
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        var cnpjNormalizado = DocumentoValidator.NormalizarDocumentoEmpregador(cnpj);
        var empregados = await _empregadoRepository.ListarAtivosPorCnpjAsync(cnpjNormalizado, cancellationToken);

        return empregados
            .Select(u => new EmpregadoResumoDto
            {
                NomeEmpregado = u.Nome,
                Cpf = u.Cpf
            })
            .ToList();
    }

    /// <inheritdoc />
    public async Task ExcluirLogicamenteAsync(
        string cnpj,
        string cpf,
        CancellationToken cancellationToken = default)
    {
        var cpfNormalizado = DocumentoValidator.NormalizarCpf(cpf);
        var cnpjNormalizado = DocumentoValidator.NormalizarDocumentoEmpregador(cnpj);

        var empregado = await _empregadoRepository.ObterPorCpfCnpjAsync(
            cpfNormalizado,
            cnpjNormalizado,
            cancellationToken: cancellationToken)
            ?? throw new EmpregadoNaoEncontradoException(cpfNormalizado, cnpjNormalizado);

        if (empregado.FlagExclusao)
        {
            throw new DomainException("Usuário já está excluído.");
        }

        await _empregadoRepository.ExcluirLogicamenteAsync(empregado.Id, DateTime.UtcNow, cancellationToken);
    }

    private static string NormalizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new DomainException("Nome é obrigatório.");
        }

        return nome.Trim().ToUpperInvariant();
    }

    private static string NormalizarPisPasep(string pisPasep)
    {
        var digitos = DocumentoNormalizer.SomenteDigitos(pisPasep);
        if (digitos.Length != 11)
        {
            throw new DomainException("PIS/PASEP inválido.");
        }

        return digitos;
    }

    private static int NormalizarCercaVirtual(int cercaVirtual)
    {
        if (cercaVirtual < 0)
        {
            throw new DomainException("Cerca virtual inválida.");
        }

        return cercaVirtual;
    }

    private static Guid NormalizarDeviceId(string deviceId)
    {
        if (string.IsNullOrWhiteSpace(deviceId)
            || !Guid.TryParse(deviceId.Trim(), out var guid)
            || guid == Guid.Empty)
        {
            throw new DomainException("DeviceId inválido.");
        }

        return guid;
    }

    private readonly record struct DadosAtivacaoEmpregado(
        string Nome,
        string Cpf,
        string PisPasep,
        string Cnpj,
        double Latitude,
        double Longitude,
        int CercaVirtual,
        Guid DeviceId);

    private static bool IdentidadeConflita(Empregado empregado, DadosAtivacaoEmpregado dados) =>
        empregado.Cpf != dados.Cpf
        || empregado.PisPasep != dados.PisPasep
        || empregado.CnpjEmpregador != dados.Cnpj;

    private static void AtualizarEmpregado(Empregado empregado, DadosAtivacaoEmpregado dados)
    {
        empregado.Nome = dados.Nome;
        empregado.Latitude = dados.Latitude;
        empregado.Longitude = dados.Longitude;
        empregado.CercaVirtual = dados.CercaVirtual;
        empregado.DeviceId = dados.DeviceId;
    }

    private static bool EmpregadoCorresponde(Empregado empregado, DadosAtivacaoEmpregado dados) =>
        empregado.Nome == dados.Nome
        && empregado.Cpf == dados.Cpf
        && empregado.PisPasep == dados.PisPasep
        && empregado.CnpjEmpregador == dados.Cnpj
        && CoordenadaComparacaoHelper.SaoEquivalentes(empregado.Latitude, dados.Latitude)
        && CoordenadaComparacaoHelper.SaoEquivalentes(empregado.Longitude, dados.Longitude)
        && empregado.CercaVirtual == dados.CercaVirtual
        && empregado.DeviceId == dados.DeviceId;

    private AtivarEmpregadoResponse CriarRespostaAtivacao(
        Guid empregadoId,
        string mensagem,
        DadosAtivacaoEmpregado dados) => new()
    {
        EmpregadoId = empregadoId,
        Mensagem = mensagem,
        Token = _geradorTokenJwt.GerarToken(dados.Cpf, dados.Cnpj, dados.DeviceId)
    };
}
