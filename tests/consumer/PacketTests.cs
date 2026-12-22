// Acceptance Test — Traces to: L2-006, L2-007, L2-008, L2-009
using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using Tutti.Station.Messages;

static class PacketTests
{
    static void Reject(Action operation)
    {
        try { operation(); }
        catch (InvalidDataException error) when (!error.ToString().Contains("secret")) { return; }
        throw new Exception("Invalid packet accepted");
    }

    public static void Run()
    {
        // Fixed wire example in docs/commands.md, independent of the generated writer.
        byte[] command = [
            .. Convert.FromHexString("1864C00700B7010000018BCFE5680000112233445546778899AABBCCDDEEFF"),
            .. """{"operator":"station","id":"11111111-2222-4333-8444-555555555555","command":"ProbeAgents","parameters":{},"mac":"JgDGtIiYuXJM0kfkm3KDUnSGmj/Y+M/+xUEujkMcFxE="}"""u8
        ];
        var node = Guid.Parse("00112233-4455-4677-8899-aabbccddeeff");
        // Tutti L2-250: raw state and failure envelopes retain nulls and precise counters.
        var sample = JsonElement.Parse("""{"cycle":9007199254740993,"data":null}""");
        for (int apid = 1; apid <= 21; apid++)
        {
            var frame = CcsdsCodec.SerializeEnvelope(apid, 16383, -1, node, sample);
            var item = CcsdsCodec.DeserializeEnvelope(frame);
            if (item.Apid != apid || item.Node != node || item.Sequence != 16383 || item.UtcMs != -1 ||
                item.Body.GetRawText() != sample.GetRawText()) throw new Exception("Envelope mismatch");
            Reject(() => CcsdsCodec.Deserialize(frame));
        }
        Reject(() => CcsdsCodec.SerializeEnvelope(23, 0, 0, node, sample));
        Reject(() => CcsdsCodec.SerializeEnvelope(1, 0, 0, node, JsonElement.Parse("[]")));
        Reject(() => CcsdsCodec.SerializeEnvelope(1, 0, 0, node, JsonElement.Parse("""{"a":1,"a":2}""")));
        var request = (CommandPacket)CcsdsCodec.Deserialize(command);
        if (request is not { Apid: 100, Sequence: 7, UtcMs: 1700000000000, Body.Command: "ProbeAgents" } ||
            request.Node != node || !CcsdsCodec.Serialize(request).SequenceEqual(command))
            throw new Exception("Command vector mismatch");
        var raw = """{ "n":1.00, "value":"\u0061" }""";
        var changed = request with { Body = request.Body with { Parameters = JsonElement.Parse(raw) } };
        var decoded = (CommandPacket)CcsdsCodec.Deserialize(CcsdsCodec.Serialize(changed));
        if (decoded.Body.Parameters.GetRawText() != raw) throw new Exception("Raw parameters changed");
        foreach (var bad in new[] { "null", "[]", "1", """{"a":1,"a":2}""" })
            Reject(() => CcsdsCodec.Serialize(request with { Body = request.Body with { Parameters = JsonElement.Parse(bad) } }));

        var reply = new CommandResponsePacket(16383, -1, node, new("a", "Accepted"));
        var bytes = CcsdsCodec.Serialize(reply);
        if (!bytes.AsSpan(0, 4).SequenceEqual(Convert.FromHexString("0816FFFF")) ||
            BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(4)) != bytes.Length - 7 ||
            CcsdsCodec.Deserialize(bytes) != reply) throw new Exception("Telemetry mismatch");
        var zero = reply with { Sequence = 0, UtcMs = long.MinValue };
        if (CcsdsCodec.Deserialize(CcsdsCodec.Serialize(zero)) != zero) throw new Exception("Zero sequence");
        foreach (var sequence in new[] { -1, 16384 }) Reject(() => CcsdsCodec.Serialize(reply with { Sequence = sequence }));
        Reject(() => CcsdsCodec.Serialize(reply with { Node = Guid.Empty }));
        Reject(() => CcsdsCodec.Serialize(reply with { Body = null! }));
        for (int i = 0; i < bytes.Length; i++) Reject(() => CcsdsCodec.Deserialize(bytes.AsSpan(0, i)));
        foreach (var (index, value) in new[] { (0, 0), (0, 24), (0, 40), (1, 1), (2, 0), (5, 0), (6, 2), (31, 255) })
        {
            var bad = bytes.ToArray();
            bad[index] = (byte)value;
            Reject(() => CcsdsCodec.Deserialize(bad));
        }
        var invalidUtf8 = bytes.ToArray();
        invalidUtf8[Array.IndexOf(invalidUtf8, (byte)'A', 31)] = 0xff;
        Reject(() => CcsdsCodec.Deserialize(invalidUtf8));
        Array.Clear(bytes, 15, 16);
        Reject(() => CcsdsCodec.Deserialize(bytes));
        foreach (var body in new[] { "[]", "{}", """{"id":"secret","id":"b","status":"c"}""",
            """{"id":2,"status":"secret"}""", """{"id":"a","status":"b","extra":1}""" })
        {
            byte[] bad = [.. CcsdsCodec.Serialize(reply)[..31], .. Encoding.UTF8.GetBytes(body)];
            BinaryPrimitives.WriteUInt16BigEndian(bad.AsSpan(4), (ushort)(bad.Length - 7));
            Reject(() => CcsdsCodec.Deserialize(bad));
        }
        var exact = reply with { Body = new(new string('x', 1452 - bytes.Length + 1), "Accepted") };
        if (CcsdsCodec.Serialize(exact).Length != 1452) throw new Exception("MTU boundary");
        var large = exact with { Body = new(exact.Body.Id + "x", "Accepted") };
        Reject(() => CcsdsCodec.Serialize(large));
        var larger = CcsdsCodec.Serialize(large, 1501);
        Reject(() => CcsdsCodec.Deserialize(larger));
        if (CcsdsCodec.Deserialize(larger, 1501) != large) throw new Exception("Custom MTU");
        Console.WriteLine("CCSDS wire vectors and rejection checks passed");
    }
}
