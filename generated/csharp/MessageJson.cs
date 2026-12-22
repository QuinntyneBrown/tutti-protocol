using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tutti.Station.Messages;

public static class MessageJson
{
    internal static readonly JsonSerializerOptions Options = new()
    {
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    internal static CommandMessage Validate(CommandMessage? value)
    {
        if (value is null || value.Operator is null || value.Id is null || value.Command is null || value.Parameters.ValueKind != JsonValueKind.Object || value.Mac is null) throw new JsonException("Invalid Command.");
        return value;
    }

    public static string SerializeCommand(CommandMessage value) =>
        JsonSerializer.Serialize(Validate(value), Options);

    public static CommandMessage DeserializeCommand(string json) =>
        Validate(JsonSerializer.Deserialize<CommandMessage>(json, Options));

    internal static CommandResponseMessage Validate(CommandResponseMessage? value)
    {
        if (value is null || value.Id is null || value.Status is null) throw new JsonException("Invalid CommandResponse.");
        return value;
    }

    public static string SerializeCommandResponse(CommandResponseMessage value) =>
        JsonSerializer.Serialize(Validate(value), Options);

    public static CommandResponseMessage DeserializeCommandResponse(string json) =>
        Validate(JsonSerializer.Deserialize<CommandResponseMessage>(json, Options));
}
