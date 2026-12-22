// Acceptance Test — L2-002, L2-003, L2-004, L2-009
using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Tutti.Station.Messages;

PacketTests.Run();
var builder = WebApplication.CreateBuilder();
builder.Logging.ClearProviders();
builder.Services.AddSignalR();
await using var app = builder.Build();
app.MapHub<EchoHub>("/messages");
app.Urls.Add("http://127.0.0.1:0");
await app.StartAsync();
var url = app.Urls.Single() + "/messages";
await using var connection = new HubConnectionBuilder().WithUrl(url).Build();
var client = new MessageClient(connection);
await connection.StartAsync();
// Invoke completion and event dispatch run independently. Wait for the next
// event on the same ordered connection before inspecting callback counts.
using var delivered = new SemaphoreSlim(0);
using var marker = connection.On("Delivered", () => { delivered.Release(); });
async Task WaitForDelivery()
{
    if (!await delivered.WaitAsync(TimeSpan.FromSeconds(5))) throw new TimeoutException("Echo");
}
var count = 0;
var first = client.OnCommandResponse(_ => count++);
var expected = new CommandResponseMessage("11111111-2222-4333-8444-555555555555", "Accepted");
using var second = client.OnCommandResponse(value => {
    if (value == expected) count++;
});
await connection.InvokeAsync("Invalid");
await client.SendCommandResponseAsync(expected);
await WaitForDelivery();
if (count != 2) throw new Exception($"C# subscriptions {count}");
first.Dispose();
await client.SendCommandResponseAsync(expected);
await WaitForDelivery();
if (count != 3) throw new Exception("Disposal");
var start = new ProcessStartInfo("node") { ArgumentList = { "client.mjs", url, MessageJson.SerializeCommandResponse(expected) } };
using var child = Process.Start(start)!;
await child.WaitForExitAsync();
if (child.ExitCode != 0)
    throw new Exception("Angular interoperability");
await app.StopAsync();
Console.WriteLine("Both installed clients passed");

public class EchoHub : Hub
{
    public async Task CommandResponse(CommandResponseMessage message)
    {
        await Clients.Caller.SendAsync("CommandResponse", message);
        await Clients.Caller.SendAsync("Delivered");
    }
    public Task Invalid() => Clients.Caller.SendAsync("CommandResponse", new { id = 1 });
}
