using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeamBridge.Api.Serialization;

public class DateTimeJsonConverter : JsonConverter<DateTime>
{
    private const string OutputFormat = "yyyy-MM-dd HH:mm:ss";

    private static readonly string[] InputFormats =
    [
        "yyyy-MM-dd'T'HH:mm:ss",
        "yyyy-MM-dd'T'HH:mm",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd HH:mm"
    ];

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;

        if (DateTime.TryParseExact(value?.Trim(), InputFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        throw new JsonException($"Date invalide : {value}");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString(OutputFormat, CultureInfo.InvariantCulture));
}
