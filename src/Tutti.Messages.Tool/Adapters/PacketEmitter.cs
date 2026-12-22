using Tutti.Messages.Application;

namespace Tutti.Messages.Adapters;

internal static class PacketEmitter
{
    public static IEnumerable<FileOutput> Emit(string package, Dictionary<string, int> apids)
    {
        string Routes(Func<string, int, string> render) =>
            string.Join("\n", apids.Select(route => render(route.Key, route.Value)));

        yield return new("csharp/CcsdsPacket.cs", $$"""
            namespace {{package}};

            public abstract record CcsdsPacket(int Sequence, long UtcMs, Guid Node)
            {
                public abstract int Apid { get; }
            }
            """);
        foreach (var (name, id) in apids)
        {
            yield return new($"csharp/{name}Packet.cs", $$"""
                namespace {{package}};

                public sealed record {{name}}Packet(int Sequence, long UtcMs, Guid Node, {{name}}Message Body)
                    : CcsdsPacket(Sequence, UtcMs, Node)
                {
                    public override int Apid => {{id}};
                }
                """);
        }

        yield return new("csharp/RawObjectConverter.cs", $$"""
            using System.Text.Json;
            using System.Text.Json.Serialization;

            namespace {{package}};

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
            """);

        var writers = Routes((name, _) =>
            $"                {name}Packet p => JsonSerializer.SerializeToUtf8Bytes(MessageJson.Validate(p.Body), Options),");
        var readers = Routes((name, id) =>
            $"                {id} => new {name}Packet(sequence, utcMs, node, MessageJson.Validate(JsonSerializer.Deserialize<{name}Message>(body, Options))),");

        yield return new("csharp/CcsdsCodec.cs", $$"""
            using System.Buffers.Binary;
            using System.Text.Encodings.Web;
            using System.Text.Json;

            namespace {{package}};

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
            {{writers}}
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
            {{readers}}
                            _ => throw new InvalidDataException("Unmapped APID.")
                        };
                    }
                    catch (Exception error) when (error is JsonException or InvalidOperationException)
                    {
                        throw new InvalidDataException("Invalid packet body.");
                    }
                }
            }
            """);
    }
}
