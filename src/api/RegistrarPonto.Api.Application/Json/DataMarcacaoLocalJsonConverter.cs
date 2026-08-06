using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using RegistrarPonto.Api.Application.Helpers;

namespace RegistrarPonto.Api.Application.Json;

/// <summary>
/// Deserializa <c>dataMarcacao</c> preservando o horário informado pelo dispositivo,
/// sem converter para UTC.
/// </summary>
public sealed class DataMarcacaoLocalJsonConverter : JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("Data/hora da marcação deve ser uma string ISO-8601.");
        }

        var texto = reader.GetString();
        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        if (!DateTimeOffset.TryParse(texto, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var offset))
        {
            throw new JsonException($"Data/hora da marcação inválida: {texto}");
        }

        return MarcacaoDataMarcacaoHelper.Normalizar(offset);
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        var normalizada = MarcacaoDataMarcacaoHelper.Normalizar(value.Value);
        writer.WriteStringValue(normalizada.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture));
    }
}
