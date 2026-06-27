using RegistrarPonto.Domain.Entities;
using RegistrarPonto.Domain.Enums;
using RegistrarPonto.Infrastructure.Persistence.Records;

namespace RegistrarPonto.Infrastructure.Persistence.Mappers;

internal static class EmpregadoMapper
{
    internal static Empregado ToDomain(EmpregadoRecord record) =>
        new()
        {
            Id = Guid.Parse(record.Id),
            Nome = record.Nome,
            Cpf = record.Cpf,
            PisPasep = record.PisPasep,
            CnpjEmpregador = record.CnpjEmpregador,
            DataCadastro = record.DataCadastro,
            Latitude = record.Latitude,
            Longitude = record.Longitude,
            CercaVirtual = record.CercaVirtual,
            DeviceId = Guid.TryParse(record.DeviceId, out var deviceId) ? deviceId : Guid.Empty,
            ModoOfflineExclusivo = record.ModoOfflineExclusivo
        };

    internal static EmpregadoRecord ToRecord(Empregado entity) =>
        new()
        {
            Id = entity.Id.ToString(),
            Nome = entity.Nome,
            Cpf = entity.Cpf,
            PisPasep = entity.PisPasep,
            CnpjEmpregador = entity.CnpjEmpregador,
            DataCadastro = entity.DataCadastro,
            Latitude = entity.Latitude,
            Longitude = entity.Longitude,
            CercaVirtual = entity.CercaVirtual,
            DeviceId = entity.DeviceId == Guid.Empty ? string.Empty : entity.DeviceId.ToString(),
            ModoOfflineExclusivo = entity.ModoOfflineExclusivo
        };
}

internal static class MarcacaoMapper
{
    internal static Marcacao ToDomain(MarcacaoRecord record) =>
        new()
        {
            Id = Guid.Parse(record.Id),
            DataMarcacao = record.DataMarcacao,
            Longitude = record.Longitude,
            Latitude = record.Latitude,
            EmpregadoId = Guid.Parse(record.EmpregadoId),
            Tipo = (TipoMarcacao)record.TipoMarcacao,
            Observacao = record.Observacao,
            SincronizadaComApi = record.SincronizadaComApi
        };

    internal static MarcacaoRecord ToRecord(Marcacao entity) =>
        new()
        {
            Id = entity.Id.ToString(),
            DataMarcacao = entity.DataMarcacao,
            Longitude = entity.Longitude,
            Latitude = entity.Latitude,
            EmpregadoId = entity.EmpregadoId.ToString(),
            TipoMarcacao = (int)entity.Tipo,
            Observacao = entity.Observacao,
            SincronizadaComApi = entity.SincronizadaComApi
        };
}

