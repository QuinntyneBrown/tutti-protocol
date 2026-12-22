using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tutti.Station.Messages;

public sealed record CommandMessage([property: JsonPropertyName("operator")] string Operator,
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("command")] string Command,
    [property: JsonPropertyName("parameters")] JsonElement Parameters,
    [property: JsonPropertyName("mac")] string Mac);