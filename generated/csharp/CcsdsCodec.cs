using System.Buffers.Binary;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Tutti.Station.Messages;

public static class CcsdsCodec
{
    private const int HeaderSize = 31;
    private const int SequenceMask = 0x3fff;
    private static readonly JsonSerializerOptions Options = new(MessageJson.Options)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new RawObjectConverter() }
    };

    private static int Limit(int pathMtu) => pathMtu is >= 576 and <= 65535
        ? pathMtu - 48 : throw new ArgumentOutOfRangeException(nameof(pathMtu));

    private static int FirstWord(int apid) => (apid == 100 ? 0x1800 : 0x0800) | apid;

    private static bool Supported(int apid) => apid is >= 1 and <= 22 or 100;

    public static byte[] SerializeEnvelope(int apid, int sequence, long utcMs, Guid node,
        JsonElement body, int pathMtu = 1500)
    {
        if (body.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Invalid packet body.");
        try
        {
            return Frame(apid, sequence, utcMs, node, JsonSerializer.SerializeToUtf8Bytes(body, Options), Limit(pathMtu));
        }
        catch (JsonException) { throw new InvalidDataException("Invalid packet body."); }
    }

    public static byte[] Serialize(CcsdsPacket packet, int pathMtu = 1500)
    {
        int limit = Limit(pathMtu);
        if (packet is null)
            throw new InvalidDataException("Invalid packet metadata.");

        byte[] body;
        try
        {
            body = packet switch
            {
                CommandResponsePacket p => JsonSerializer.SerializeToUtf8Bytes(MessageJson.Validate(p.Body), Options),
                CommandPacket p => JsonSerializer.SerializeToUtf8Bytes(MessageJson.Validate(p.Body), Options),
                _ => throw new InvalidDataException("Unknown packet type.")
            };
        }
        catch (JsonException) { throw new InvalidDataException("Invalid packet body."); }
        return Frame(packet.Apid, packet.Sequence, packet.UtcMs, packet.Node, body, limit);
    }

    private static byte[] Frame(int apid, int sequence, long utcMs, Guid node, byte[] body, int limit)
    {
        if (!Supported(apid) || sequence is < 0 or > SequenceMask || node == Guid.Empty)
            throw new InvalidDataException("Invalid packet metadata.");
        if (body.Length > limit - HeaderSize)
            throw new InvalidDataException("Packet exceeds path MTU.");

        var bytes = new byte[HeaderSize + body.Length];
        BinaryPrimitives.WriteUInt16BigEndian(bytes, (ushort)FirstWord(apid));
        BinaryPrimitives.WriteUInt16BigEndian(bytes.AsSpan(2), (ushort)(0xc000 | sequence));
        BinaryPrimitives.WriteUInt16BigEndian(bytes.AsSpan(4), (ushort)(bytes.Length - 7));
        bytes[6] = 1;
        BinaryPrimitives.WriteInt64BigEndian(bytes.AsSpan(7), utcMs);
        node.TryWriteBytes(bytes.AsSpan(15), bigEndian: true, out _);
        body.CopyTo(bytes, HeaderSize);
        return bytes;
    }

    private static (int, int, long, Guid) Header(ReadOnlySpan<byte> bytes, int pathMtu)
    {
        int limit = Limit(pathMtu);
        if (bytes.Length < HeaderSize + 2 || bytes.Length > limit || bytes[6] != 1 ||
            BinaryPrimitives.ReadUInt16BigEndian(bytes[4..]) != bytes.Length - 7)
            throw new InvalidDataException("Invalid packet size or schema.");

        int header = BinaryPrimitives.ReadUInt16BigEndian(bytes);
        int apid = header & 0x07ff;
        int count = BinaryPrimitives.ReadUInt16BigEndian(bytes[2..]);
        var node = new Guid(bytes[15..HeaderSize], bigEndian: true);
        if (!Supported(apid) || header != FirstWord(apid) || count < 0xc000 || node == Guid.Empty)
            throw new InvalidDataException("Invalid packet header.");

        int sequence = count & SequenceMask;
        long utcMs = BinaryPrimitives.ReadInt64BigEndian(bytes[7..]);
        return (apid, sequence, utcMs, node);
    }

    public static (int Apid, int Sequence, long UtcMs, Guid Node, JsonElement Body)
        DeserializeEnvelope(ReadOnlySpan<byte> bytes, int pathMtu = 1500)
    {
        var (apid, sequence, utcMs, node) = Header(bytes, pathMtu);
        try
        {
            var body = JsonElement.Parse(bytes[HeaderSize..], new JsonDocumentOptions { AllowDuplicateProperties = false });
            if (body.ValueKind == JsonValueKind.Object) return (apid, sequence, utcMs, node, body);
        }
        catch (JsonException) { throw new InvalidDataException("Invalid packet body."); }
        throw new InvalidDataException("Invalid packet body.");
    }

    public static CcsdsPacket Deserialize(ReadOnlySpan<byte> bytes, int pathMtu = 1500)
    {
        var (apid, sequence, utcMs, node) = Header(bytes, pathMtu);
        var body = bytes[HeaderSize..];
        try
        {
            return apid switch
            {
                22 => new CommandResponsePacket(sequence, utcMs, node, MessageJson.Validate(JsonSerializer.Deserialize<CommandResponseMessage>(body, Options))),
                100 => new CommandPacket(sequence, utcMs, node, MessageJson.Validate(JsonSerializer.Deserialize<CommandMessage>(body, Options))),
                _ => throw new InvalidDataException("Unmapped APID.")
            };
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException)
        {
            throw new InvalidDataException("Invalid packet body.");
        }
    }
}