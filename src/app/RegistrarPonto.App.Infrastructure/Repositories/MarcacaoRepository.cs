using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Infrastructure.Persistence;
using RegistrarPonto.Infrastructure.Persistence.Mappers;
using RegistrarPonto.Infrastructure.Persistence.Records;

namespace RegistrarPonto.Infrastructure.Repositories;

/// <summary>
/// Persistência SQLite para marcações usando <see cref="SQLite.SQLiteAsyncConnection"/>.
/// </summary>
public sealed class MarcacaoRepository(AppDatabase database) : IMarcacaoRepository
{
    /// <inheritdoc />
    public async Task AdicionarAsync(Marcacao marcacao)
    {
        IdentificadorValidator.ValidarIdInformado(marcacao.Id);
        await database.InitializeAsync();
        await database.Connection.InsertAsync(MarcacaoMapper.ToRecord(marcacao));
    }

    /// <inheritdoc />
    public async Task AtualizarAsync(Marcacao marcacao)
    {
        await database.InitializeAsync();
        await database.Connection.UpdateAsync(MarcacaoMapper.ToRecord(marcacao));
    }

    /// <inheritdoc />
    public async Task RemoverAsync(Guid id)
    {
        await database.InitializeAsync();
        await database.Connection.DeleteAsync<MarcacaoRecord>(id.ToString());
    }

    /// <inheritdoc />
    public async Task<Marcacao?> ObterPorIdAsync(Guid id)
    {
        await database.InitializeAsync();

        var record = await database.Connection.FindAsync<MarcacaoRecord>(id.ToString());
        return record is null ? null : MarcacaoMapper.ToDomain(record);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Marcacao>> ListarPorEmpregadoAsync(Guid empregadoId)
    {
        await database.InitializeAsync();

        var empregadoIdText = empregadoId.ToString();
        var records = await database.Connection
            .Table<MarcacaoRecord>()
            .Where(m => m.EmpregadoId == empregadoIdText)
            .OrderByDescending(m => m.DataMarcacao)
            .ToListAsync();

        return records.Select(MarcacaoMapper.ToDomain);
    }

    /// <inheritdoc />
    public async Task<Marcacao?> ObterUltimaMarcacaoDoDiaAsync(
        Guid empregadoId,
        DateTime dataReferencia,
        Guid marcacaoIdIgnorar = default)
    {
        await database.InitializeAsync();

        var empregadoIdText = empregadoId.ToString();
        var inicio = dataReferencia.Date;
        var fim = dataReferencia.Date.AddDays(1).AddTicks(-1);
        var ignorarIdText = marcacaoIdIgnorar.ToString();

        var records = await database.Connection
            .Table<MarcacaoRecord>()
            .Where(m => m.EmpregadoId == empregadoIdText
                        && m.DataMarcacao >= inicio
                        && m.DataMarcacao <= fim
                        && m.Id != ignorarIdText)
            .OrderByDescending(m => m.DataMarcacao)
            .Take(1)
            .ToListAsync();

        var record = records.FirstOrDefault();
        return record is null ? null : MarcacaoMapper.ToDomain(record);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Marcacao>> ListarPorEmpregadoEPeriodoAsync(
        Guid empregadoId,
        DateTime dataInicio,
        DateTime dataFim)
    {
        await database.InitializeAsync();

        var empregadoIdText = empregadoId.ToString();
        var inicio = dataInicio.Date;
        var fim = dataFim.Date.AddDays(1).AddTicks(-1);

        var records = await database.Connection
            .Table<MarcacaoRecord>()
            .Where(m => m.EmpregadoId == empregadoIdText
                        && m.DataMarcacao >= inicio
                        && m.DataMarcacao <= fim)
            .OrderByDescending(m => m.DataMarcacao)
            .ToListAsync();

        return records.Select(MarcacaoMapper.ToDomain);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Marcacao>> ListarPendentesSincronizacaoAsync(
        CancellationToken cancellationToken = default)
    {
        await database.InitializeAsync();

        var records = await database.Connection
            .Table<MarcacaoRecord>()
            .Where(m => m.SincronizadaComApi == false)
            .OrderBy(m => m.DataMarcacao)
            .ToListAsync();

        cancellationToken.ThrowIfCancellationRequested();

        return records.Select(MarcacaoMapper.ToDomain).ToList();
    }
}

