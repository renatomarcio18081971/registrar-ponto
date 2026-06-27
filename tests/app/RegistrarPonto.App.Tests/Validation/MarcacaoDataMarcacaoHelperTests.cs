using System.Text.Json;
using RegistrarPonto.Application.Validation;

namespace RegistrarPonto.Tests.Validation;

public sealed class MarcacaoDataMarcacaoHelperTests
{
    [Fact]
    public void ParaEnvioApi_preserva_horario_local_sem_offset_utc()
    {
        var local = new DateTime(2026, 6, 27, 18, 15, 0, DateTimeKind.Local);

        var normalizada = MarcacaoDataMarcacaoHelper.ParaEnvioApi(local);
        var json = JsonSerializer.Serialize(normalizada);

        Assert.Equal(new DateTime(2026, 6, 27, 18, 15, 0, DateTimeKind.Unspecified), normalizada);
        Assert.Equal("\"2026-06-27T18:15:00\"", json);
    }

    [Fact]
    public void ParaEnvioApi_converte_utc_para_horario_local_do_dispositivo()
    {
        var utc = new DateTime(2026, 6, 27, 21, 15, 0, DateTimeKind.Utc);
        var esperado = DateTime.SpecifyKind(utc.ToLocalTime(), DateTimeKind.Unspecified);

        var normalizada = MarcacaoDataMarcacaoHelper.ParaEnvioApi(utc);

        Assert.Equal(esperado, normalizada);
    }
}
