using System.Text.Json;
using RegistrarPonto.Api.Application.DTOs.Marcacoes;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Json;

namespace RegistrarPonto.Api.Tests.Application;

public sealed class MarcacaoDataMarcacaoHelperTests
{
    [Fact]
    public void Normalizar_DateTimeOffset_brasil_preserva_horario_de_parede()
    {
        var offset = DateTimeOffset.Parse("2026-06-27T18:15:00-03:00");

        var normalizada = MarcacaoDataMarcacaoHelper.Normalizar(offset);

        Assert.Equal(new DateTime(2026, 6, 27, 18, 15, 0, DateTimeKind.Unspecified), normalizada);
    }

    [Fact]
    public void Deserialize_request_com_offset_nao_converte_para_utc()
    {
        var json = """
            {
              "id": "33333333-3333-3333-3333-333333333333",
              "tipoMarcacao": 1,
              "dataMarcacao": "2026-06-27T18:15:00-03:00",
              "dadosMarcacao": { "latitude": 0, "longitude": 0 }
            }
            """;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new DataMarcacaoLocalJsonConverter() }
        };

        var request = JsonSerializer.Deserialize<RegistrarMarcacaoRequest>(json, options);

        Assert.NotNull(request);
        Assert.Equal(new DateTime(2026, 6, 27, 18, 15, 0, DateTimeKind.Unspecified), request!.DataMarcacao);
    }
}
