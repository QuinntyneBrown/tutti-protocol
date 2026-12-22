using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tutti.Station.Messages;

public sealed record CommandResponseMessage([property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("status")] string Status);