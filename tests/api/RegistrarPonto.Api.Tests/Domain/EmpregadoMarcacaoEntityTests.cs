using RegistrarPonto.Api.Domain.Entities;
using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Tests.Domain;

/// <summary>
/// Testes das entidades Empregado e Marcacao da API.
/// </summary>
public sealed class EmpregadoMarcacaoEntityTests
{
    [Fact]
    public void Empregado_deve_iniciar_com_flag_exclusao_falsa()
    {
        var empregado = new Empregado();

        Assert.False(empregado.FlagExclusao);
        Assert.Null(empregado.DataExclusao);
    }

    [Fact]
    public void Empregado_deve_possuir_device_id()
    {
        var deviceId = Guid.NewGuid();
        var empregado = new Empregado { DeviceId = deviceId };

        Assert.Equal(deviceId, empregado.DeviceId);
    }

    [Fact]
    public void Marcacao_deve_iniciar_com_flag_exclusao_falsa()
    {
        var marcacao = new Marcacao();

        Assert.False(marcacao.FlagExclusao);
        Assert.Null(marcacao.DataExclusao);
    }

    [Fact]
    public void Marcacao_deve_armazenar_tipo_e_empregado()
    {
        var empregadoId = Guid.NewGuid();
        var marcacao = new Marcacao
        {
            EmpregadoId = empregadoId,
            Tipo = TipoMarcacao.Entrada,
            DataMarcacao = new DateTime(2026, 6, 24, 8, 0, 0, DateTimeKind.Utc)
        };

        Assert.Equal(empregadoId, marcacao.EmpregadoId);
        Assert.Equal(TipoMarcacao.Entrada, marcacao.Tipo);
    }
}

