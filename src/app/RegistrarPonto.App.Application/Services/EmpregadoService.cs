using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Services;

/// <summary>
/// Regras de negócio para cadastro e manutenção de empregados.
/// </summary>
public sealed class EmpregadoService(
    IEmpregadoRepository empregadoRepository,
    IMarcacaoRepository marcacaoRepository,
    IDeviceIdProvider deviceIdProvider)
{
    /// <summary>
    /// Cadastra um novo empregado após validar CPF e campos obrigatórios.
    /// </summary>
    public async Task<Empregado> CadastrarAsync(Empregado empregado)
    {
        ValidarEmpregado(empregado);

        empregado.Id = IdentificadorValidator.GarantirId(empregado.Id);
        IdentificadorValidator.ValidarIdInformado(empregado.Id);
        empregado.Cpf = DocumentoFormatter.NormalizarCpf(empregado.Cpf);
        empregado.PisPasep = DocumentoFormatter.NormalizarPisPasep(empregado.PisPasep);
        empregado.CnpjEmpregador = DocumentoFormatter.NormalizarCnpj(empregado.CnpjEmpregador);
        empregado.DataCadastro = empregado.DataCadastro == default ? DateTime.Now : empregado.DataCadastro;
        empregado.DeviceId = deviceIdProvider.ObterOuCriarDeviceId();

        await empregadoRepository.AdicionarAsync(empregado);
        return empregado;
    }

    /// <summary>
    /// Atualiza os dados de um empregado existente.
    /// </summary>
    public async Task AtualizarAsync(Empregado empregado)
    {
        ValidarEmpregado(empregado);

        IdentificadorValidator.ValidarIdInformado(empregado.Id);

        var existente = await empregadoRepository.ObterPorIdAsync(empregado.Id)
            ?? throw new InvalidOperationException("Usuário não encontrado para atualização.");

        await GarantirEmpregadoSemMarcacoesAsync(existente.Id);

        empregado.Cpf = DocumentoFormatter.NormalizarCpf(empregado.Cpf);
        empregado.PisPasep = DocumentoFormatter.NormalizarPisPasep(empregado.PisPasep);
        empregado.CnpjEmpregador = DocumentoFormatter.NormalizarCnpj(empregado.CnpjEmpregador);
        empregado.DataCadastro = existente.DataCadastro;
        empregado.DeviceId = deviceIdProvider.ObterOuCriarDeviceId();

        await empregadoRepository.AtualizarAsync(empregado);
    }

    /// <summary>
    /// Atualiza somente a preferência de operação offline exclusiva do empregado.
    /// </summary>
    public async Task AtualizarModoOfflineExclusivoAsync(Guid empregadoId, bool modoOfflineExclusivo)
    {
        if (empregadoId == Guid.Empty)
        {
            throw new ArgumentException("Identificador do empregado é obrigatório.", nameof(empregadoId));
        }

        var existente = await empregadoRepository.ObterPorIdAsync(empregadoId)
            ?? throw new InvalidOperationException("Usuário não encontrado para atualização.");

        existente.ModoOfflineExclusivo = modoOfflineExclusivo;
        await empregadoRepository.AtualizarAsync(existente);
    }

    /// <summary>
    /// Remove um empregado pelo identificador.
    /// </summary>
    public async Task RemoverAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Identificador do empregado é obrigatório.", nameof(id));
        }

        var existente = await empregadoRepository.ObterPorIdAsync(id)
            ?? throw new InvalidOperationException("Usuário não encontrado para remoção.");

        await GarantirEmpregadoSemMarcacoesAsync(existente.Id);

        await empregadoRepository.RemoverAsync(existente.Id);
    }

    /// <summary>
    /// Obtém um empregado pelo identificador.
    /// </summary>
    public Task<Empregado?> ObterPorIdAsync(Guid id) =>
        empregadoRepository.ObterPorIdAsync(id);

    /// <summary>
    /// Lista todos os empregados cadastrados.
    /// </summary>
    public Task<IEnumerable<Empregado>> ListarTodosAsync() =>
        empregadoRepository.ListarTodosAsync();

    private async Task GarantirEmpregadoSemMarcacoesAsync(Guid empregadoId)
    {
        var marcacoes = (await marcacaoRepository.ListarPorEmpregadoAsync(empregadoId)).ToList();
        if (marcacoes.Count > 0)
        {
            throw new InvalidOperationException(
                "Este perfil possui marcações de ponto e não pode ser editado ou excluído.");
        }
    }

    private static void ValidarEmpregado(Empregado empregado)
    {
        ArgumentNullException.ThrowIfNull(empregado);

        if (string.IsNullOrWhiteSpace(empregado.Nome))
        {
            throw new ArgumentException("Nome é obrigatório.", nameof(empregado));
        }

        if (string.IsNullOrWhiteSpace(empregado.Cpf))
        {
            throw new ArgumentException("CPF é obrigatório.", nameof(empregado));
        }

        if (!CpfValidator.EhValido(empregado.Cpf))
        {
            throw new ArgumentException("CPF inválido.", nameof(empregado));
        }

        if (string.IsNullOrWhiteSpace(empregado.PisPasep))
        {
            throw new ArgumentException("PIS/PASEP é obrigatório.", nameof(empregado));
        }

        if (string.IsNullOrWhiteSpace(empregado.CnpjEmpregador))
        {
            throw new ArgumentException("CPF/CNPJ do empregador é obrigatório.", nameof(empregado));
        }

        if (!DocumentoFormatter.EhDocumentoEmpregadorValido(empregado.CnpjEmpregador))
        {
            throw new ArgumentException(DocumentoEmpregadorValidator.MensagemInvalido, nameof(empregado));
        }

        if (empregado.CercaVirtual < 0)
        {
            throw new ArgumentException("A cerca virtual deve ser um valor inteiro maior ou igual a zero.", nameof(empregado));
        }
    }
}

