using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;

namespace Tutti.Station.Messages;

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