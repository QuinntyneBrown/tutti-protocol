using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tutti.Station.Messages;

public sealed record CommandMessage([property: JsonPropertyName("operator")] string Operator,
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("command")] string Command,
    [property: JsonPropertyName("parameters")] JsonElement Parameters,
    [property: JsonPropertyName("mac")] string Mac);

public sealed record CommandResponseMessage([property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("status")] string Status);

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

public sealed class MessageClient(HubConnection connection)
{
    public Task SendCommandAsync(CommandMessage value, CancellationToken cancellationToken = default)
    {
        return connection.InvokeAsync("Command", MessageJson.Validate(value), cancellationToken);
    }

    public IDisposable OnCommand(Action<CommandMessage> handler) =>
        connection.On<JsonElement>("Command", element =>
        {
            CommandMessage value;
            try { value = MessageJson.DeserializeCommand(element.GetRawText()); }
            catch (JsonException) { return; }
            handler(value);
        });

    public Task SendCommandResponseAsync(CommandResponseMessage value, CancellationToken cancellationToken = default)
    {
        return connection.InvokeAsync("CommandResponse", MessageJson.Validate(value), cancellationToken);
    }

    public IDisposable OnCommandResponse(Action<CommandResponseMessage> handler) =>
        connection.On<JsonElement>("CommandResponse", element =>
        {
            CommandResponseMessage value;
            try { value = MessageJson.DeserializeCommandResponse(element.GetRawText()); }
            catch (JsonException) { return; }
            handler(value);
        });
}