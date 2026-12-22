using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tutti.Station.Messages;

// A signed command covers the original parameters JSON, including whitespace.
internal sealed class RawObjectConverter : JsonConverter<JsonElement>
{
    private static readonly JsonDocumentOptions Strict = new() { AllowDuplicateProperties = false };

    public override JsonElement Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        var value = JsonElement.ParseValue(ref reader);
        return JsonElement.Parse(value.GetRawText(), Strict);
    }

    public override void Write(Utf8JsonWriter writer, JsonElement value, JsonSerializerOptions options)
    {
        var raw = value.GetRawText();
        using var document = JsonDocument.Parse(raw, Strict);
        writer.WriteRawValue(raw);
    }
}