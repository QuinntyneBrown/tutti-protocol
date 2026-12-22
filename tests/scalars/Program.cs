// Acceptance Test — L2-002, L2-003, L2-004
using System.Diagnostics;
using System.Text.Json;
using Tutti.Station.Messages;

PacketTests.Run();
var sample = new SampleMessage("héllo", int.MinValue, true, 1.5);
var json = MessageJson.SerializeSample(sample);
if (MessageJson.DeserializeSample(json) != sample) throw new Exception("Round trip");
foreach (var invalid in new[] { "{}", "null", json.Replace("true", "null"),
    json.Replace("true", "\"true\""), json.Replace("-2147483648", "2147483648"),
    json.Replace("{", "{\"extra\":0,"), """{"label":null,"count":1,"active":true,"rate":1}""" })
{
    try { MessageJson.DeserializeSample(invalid); throw new Exception("Invalid JSON accepted"); }
    catch (JsonException) { }
}
try { MessageJson.SerializeSample(sample with { Rate = double.NaN }); throw new Exception("NaN"); }
catch (JsonException) { }

try { MessageJson.SerializeSample(sample with { Label = null! }); throw new Exception("Null string"); }
catch (JsonException) { }

using var child = Process.Start(new ProcessStartInfo("node") { ArgumentList = { "client.mjs", json } })!;
await child.WaitForExitAsync();
if (child.ExitCode != 0 || MessageJson.DeserializeSample(File.ReadAllText("sample.json")) != sample)
    throw new Exception("Angular interoperability");
