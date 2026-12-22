using System.Text.RegularExpressions;

namespace Tutti.Messages.Domain;

public record Message(string Name, Dictionary<string, string> Fields);

public record Contract(string Name, string Version, Message[] Messages, Dictionary<string, int> Apids)
{
    private const string Identifier = @"\A[A-Z][a-zA-Z0-9]{0,63}\z";
    private const string Field = @"\A[a-z][a-zA-Z0-9]{0,63}\z";
    private const string Release = @"\A(0|[1-9][0-9]{0,5})(\.(0|[1-9][0-9]{0,5})){2}\z";

    public void Validate()
    {
        if (!Regex.IsMatch(Name, Identifier) || !Regex.IsMatch(Version, Release))
            throw new InvalidDataException("Invalid contract name or version.");
        if (Messages.Length is < 1 or > 256 || Collide(Messages.Select(m => m.Name)))
            throw new InvalidDataException("Expected 1–256 distinct messages.");

        if (Apids.Values.Distinct().Count() != Apids.Count ||
            Apids.Any(route => route.Value is not (>= 1 and <= 22 or 100) ||
                route.Key.Equals("Ccsds", StringComparison.OrdinalIgnoreCase) || !Messages.Any(message => message.Name == route.Key)))
            throw new InvalidDataException("Expected distinct APIDs 1–22 or 100 for known packet types.");

        foreach (var message in Messages)
        {
            if (!Regex.IsMatch(message.Name, Identifier) || message.Fields.Count > 64 ||
                Collide(message.Fields.Keys))
                throw new InvalidDataException("Invalid message name, duplicate fields or more than 64 fields.");
            foreach (var (key, type) in message.Fields)
            {
                if (!Regex.IsMatch(key, Field) || key == "constructor" ||
                    key.Equals(message.Name + "Message", StringComparison.OrdinalIgnoreCase) ||
                    key is "equalityContract" or "clone" or "printMembers" or "deconstruct" or
                        "toString" or "getHashCode" or "equals" or "getType")
                    throw new InvalidDataException("Invalid or reserved field name.");
                if (type is not ("string" or "boolean" or "integer" or "number" or "object"))
                    throw new InvalidDataException("Unsupported field type.");
            }
        }
    }

    private static bool Collide(IEnumerable<string> names)
        => names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Count();
}
