using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Validation;
using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Infrastructure.Persistence;
using RegistrarPonto.Infrastructure.Persistence.Mappers;
using RegistrarPonto.Infrastructure.Persistence.Records;

namespace RegistrarPonto.Infrastructure.Repositories;

/// <summary>
/// Persistência SQLite para empregados usando <see cref="SQLite.SQLiteAsyncConnection"/>.
/// </summary>
public sealed class EmpregadoRepository(AppDatabase database) : IEmpregadoRepository
{
    /// <inheritdoc />
    public async Task AdicionarAsync(Empregado empregado)
    {
        IdentificadorValidator.ValidarIdInformado(empregado.Id);
        await database.InitializeAsync();
        await database.Connection.InsertAsync(EmpregadoMapper.ToRecord(empregado));
    }

    /// <inheritdoc />
    public async Task AtualizarAsync(Empregado empregado)
    {
        await database.InitializeAsync();
        await database.Connection.UpdateAsync(EmpregadoMapper.ToRecord(empregado));
    }

    /// <inheritdoc />
    public async Task RemoverAsync(Guid id)
    {
        await database.InitializeAsync();
        await database.Connection.DeleteAsync<EmpregadoRecord>(id.ToString());
    }

    /// <inheritdoc />
    public async Task<Empregado?> ObterPorIdAsync(Guid id)
    {
        await database.InitializeAsync();

        var record = await database.Connection.FindAsync<EmpregadoRecord>(id.ToString());
        return record is null ? null : EmpregadoMapper.ToDomain(record);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Empregado>> ListarTodosAsync()
    {
        await database.InitializeAsync();

        var records = await database.Connection.Table<EmpregadoRecord>().ToListAsync();
        return records.Select(EmpregadoMapper.ToDomain);
    }
}

