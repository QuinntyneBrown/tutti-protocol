using Tutti.Messages.Application;
using Tutti.Messages.Domain;

namespace Tutti.Messages.Adapters;

internal sealed class CSharpEmitter : IEmitter
{
    public IEnumerable<FileOutput> Emit(Contract contract)
    {
        var package = $"Tutti.{contract.Name}.Messages";
        if (contract.Apids.Count > 0)
        {
            foreach (var file in PacketEmitter.Emit(package, contract.Apids))
                yield return file;
        }
        yield return new("csharp/Messages.csproj", $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
                <AssemblyName>{package}</AssemblyName>
                <Version>{contract.Version}</Version>
                <AssemblyVersion>1.0.0.0</AssemblyVersion>
                <FileVersion>1.0.0.0</FileVersion>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Microsoft.AspNetCore.SignalR.Client" Version="10.0.16" />
              </ItemGroup>
            </Project>
            """);
        string Join(Func<Message, string> render) => string.Join("\n\n", contract.Messages.Select(render));
        foreach (var message in contract.Messages)
        {
            yield return new($"csharp/{message.Name}Message.cs", $$"""
                using System.Text.Json;
                using System.Text.Json.Serialization;

                namespace {{package}};

                {{Record(message)}}
                """);
        }

        yield return new("csharp/MessageJson.cs", $$"""
            using System.Text.Json;
            using System.Text.Json.Serialization;

            namespace {{package}};

            public static class MessageJson
            {
                internal static readonly JsonSerializerOptions Options = new()
                {
                    RespectRequiredConstructorParameters = true,
                    RespectNullableAnnotations = true,
                    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                    AllowDuplicateProperties = false
                };

            {{Join(Codec)}}
            }

            """);
        yield return new("csharp/MessageClient.cs", $$"""
            using Microsoft.AspNetCore.SignalR.Client;
            using System.Text.Json;

            namespace {{package}};

            public sealed class MessageClient(HubConnection connection)
            {
            {{Join(Client)}}
            }
            """);
    }

    private static string Record(Message message)
    {
        var fields = message.Fields.Select(field =>
        {
            var type = field.Value switch
            {
                "integer" => "int", "number" => "double", "boolean" => "bool", "string" => "string",
                "object" => "JsonElement",
                _ => throw new InvalidOperationException()
            };
            var name = char.ToUpperInvariant(field.Key[0]) + field.Key[1..];
            return $"[property: JsonPropertyName(\"{field.Key}\")] {type} {name}";
        });
        return $"public sealed record {message.Name}Message({string.Join(",\n    ", fields)});";
    }

    private static string Codec(Message message)
    {
        var n = message.Name;
        var checks = message.Fields.Select(field =>
        {
            var property = char.ToUpperInvariant(field.Key[0]) + field.Key[1..];
            return field.Value switch
            {
                "number" => $" || !double.IsFinite(value.{property})",
                "object" => $" || value.{property}.ValueKind != JsonValueKind.Object",
                "string" => $" || value.{property} is null",
                _ => ""
            };
        });
        return $$"""
                internal static {{n}}Message Validate({{n}}Message? value)
                {
                    if (value is null{{string.Concat(checks)}}) throw new JsonException("Invalid {{n}}.");
                    return value;
                }

                public static string Serialize{{n}}({{n}}Message value) =>
                    JsonSerializer.Serialize(Validate(value), Options);

                public static {{n}}Message Deserialize{{n}}(string json) =>
                    Validate(JsonSerializer.Deserialize<{{n}}Message>(json, Options));
            """;
    }

    private static string Client(Message message)
    {
        var n = message.Name;
        return $$"""
                public Task Send{{n}}Async({{n}}Message value, CancellationToken cancellationToken = default)
                {
                    return connection.InvokeAsync("{{n}}", MessageJson.Validate(value), cancellationToken);
                }

                public IDisposable On{{n}}(Action<{{n}}Message> handler) =>
                    connection.On<JsonElement>("{{n}}", element =>
                    {
                        {{n}}Message value;
                        try { value = MessageJson.Deserialize{{n}}(element.GetRawText()); }
                        catch (JsonException) { return; }
                        handler(value);
                    });
            """;
    }
}
