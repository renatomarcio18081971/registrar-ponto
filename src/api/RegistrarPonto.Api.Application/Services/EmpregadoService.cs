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

    public EmpregadoService(IEmpregadoRepository empregadoRepository)
    {
        _empregadoRepository = empregadoRepository;
    }

    /// <inheritdoc />
    public async Task<AtivarEmpregadoResponse> AtivarAsync(
        string id,
        string nome,
        string cpf,
        string pisPasep,
        string cnpj,
        double latitude,
        double longitude,
        int cercaVirtual,
        string deviceId,
        Func<string, string, Guid, string> gerarToken,
        CancellationToken cancellationToken = default)
    {
        var idNormalizado = IdentificadorNormalizer.Normalizar(id);
        var nomeNormalizado = NormalizarNome(nome);
        var cpfNormalizado = NormalizarCpf(cpf);
        var pisPasepNormalizado = NormalizarPisPasep(pisPasep);
        var cnpjNormalizado = NormalizarCnpj(cnpj);
        var deviceIdNormalizado = NormalizarDeviceId(deviceId);
        var cercaVirtualNormalizada = NormalizarCercaVirtual(cercaVirtual);

        var existentePorId = await _empregadoRepository.ObterPorIdAsync(
            idNormalizado,
            incluirExcluidos: true,
            cancellationToken);

        if (existentePorId is not null)
        {
            if (!EmpregadoCorresponde(
                    existentePorId,
                    nomeNormalizado,
                    cpfNormalizado,
                    pisPasepNormalizado,
                    cnpjNormalizado,
                    latitude,
                    longitude,
                    cercaVirtualNormalizada,
                    deviceIdNormalizado))
            {
                throw new IdentificadorConflitanteException();
            }

            if (existentePorId.FlagExclusao)
            {
                throw new EmpregadoJaCadastradoException(cpfNormalizado, cnpjNormalizado);
            }

            return CriarRespostaAtivacao(
                existentePorId.Id,
                "Usuário já estava ativado.",
                gerarToken,
                cpfNormalizado,
                cnpjNormalizado,
                deviceIdNormalizado);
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
        var empregado = new Empregado
        {
            Id = idNormalizado,
            Nome = nomeNormalizado,
            Cpf = cpfNormalizado,
            PisPasep = pisPasepNormalizado,
            CnpjEmpregador = cnpjNormalizado,
            Latitude = latitude,
            Longitude = longitude,
            CercaVirtual = cercaVirtualNormalizada,
            DeviceId = deviceIdNormalizado,
            DataCadastro = agora,
            DataInclusao = agora,
            FlagExclusao = false
        };

        await _empregadoRepository.InserirAsync(empregado, cancellationToken);

        return CriarRespostaAtivacao(
            empregado.Id,
            "Usuário ativado com sucesso.",
            gerarToken,
            cpfNormalizado,
            cnpjNormalizado,
            deviceIdNormalizado);
    }

    /// <inheritdoc />
    public async Task<RenovarTokenResponse> RenovarTokenAsync(
        string cpf,
        string cnpj,
        string deviceId,
        Func<string, string, Guid, string> gerarToken,
        CancellationToken cancellationToken = default)
    {
        var cpfNormalizado = NormalizarCpf(cpf);
        var cnpjNormalizado = NormalizarCnpj(cnpj);
        var deviceIdNormalizado = NormalizarDeviceId(deviceId);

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
            Token = gerarToken(cpfNormalizado, cnpjNormalizado, deviceIdNormalizado)
        };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<EmpregadoResumoDto>> ListarPorCnpjAsync(
        string cnpj,
        CancellationToken cancellationToken = default)
    {
        var cnpjNormalizado = NormalizarCnpj(cnpj);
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
        var cpfNormalizado = NormalizarCpf(cpf);
        var cnpjNormalizado = NormalizarCnpj(cnpj);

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

    private static bool EmpregadoCorresponde(
        Empregado empregado,
        string nome,
        string cpf,
        string pisPasep,
        string cnpj,
        double latitude,
        double longitude,
        int cercaVirtual,
        Guid deviceId) =>
        empregado.Nome == nome
        && empregado.Cpf == cpf
        && empregado.PisPasep == pisPasep
        && empregado.CnpjEmpregador == cnpj
        && empregado.Latitude == latitude
        && empregado.Longitude == longitude
        && empregado.CercaVirtual == cercaVirtual
        && empregado.DeviceId == deviceId;

    private static AtivarEmpregadoResponse CriarRespostaAtivacao(
        Guid empregadoId,
        string mensagem,
        Func<string, string, Guid, string> gerarToken,
        string cpf,
        string cnpj,
        Guid deviceId) => new()
    {
        EmpregadoId = empregadoId,
        Mensagem = mensagem,
        Token = gerarToken(cpf, cnpj, deviceId)
    };
}

