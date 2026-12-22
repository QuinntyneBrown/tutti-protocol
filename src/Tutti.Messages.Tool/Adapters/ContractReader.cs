using System.Text.Json;
using Tutti.Messages.Domain;

namespace Tutti.Messages.Adapters;

internal static class ContractReader
{
    public static Contract Read(string path)
    {
        const int limit = 1024 * 1024;
        using var stream = File.OpenRead(path);
        var bytes = new byte[limit + 1];
        int length = stream.ReadAtLeast(bytes, bytes.Length, throwOnEndOfStream: false);
        if (length > limit) throw new InvalidDataException("Definition exceeds 1 MiB.");

        using var document = JsonDocument.Parse(bytes.AsMemory(0, length),
            new JsonDocumentOptions { AllowDuplicateProperties = false, MaxDepth = 3 });
        var root = document.RootElement;
        if (root.EnumerateObject().Any(p => p.Name is not ("name" or "version" or "messages" or "apids")))
            throw new InvalidDataException("Unexpected definition property.");
        var messages = root.GetProperty("messages").EnumerateObject()
            .Select(m => new Message(m.Name, m.Value.EnumerateObject()
                .ToDictionary(p => p.Name, p => p.Value.GetString() ?? ""))).ToArray();
        var apids = new Dictionary<string, int>();
        if (root.TryGetProperty("apids", out var routes))
        {
            foreach (var route in routes.EnumerateObject())
            {
                if (!route.Value.TryGetInt32(out var id))
                    throw new InvalidDataException("Expected an integer APID.");
                apids.Add(route.Name, id);
            }
        }
        return new(root.GetProperty("name").GetString() ?? "",
            root.GetProperty("version").GetString() ?? "", messages, apids);
    }
}
