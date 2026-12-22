using System.Text.Json;
using Tutti.Messages.Application;
using Tutti.Messages.Domain;

namespace Tutti.Messages.Adapters;

internal sealed class AngularEmitter : IEmitter
{
    private static string ModuleName(Message message) =>
        JsonNamingPolicy.KebabCaseLower.ConvertName(message.Name + "Message");

    public IEnumerable<FileOutput> Emit(Contract contract)
    {
        yield return new("angular/package.json", $$"""
            {
              "name": "tutti-{{contract.Name.ToLowerInvariant()}}-messages",
              "version": "{{contract.Version}}",
              "type": "module",
              "exports": { ".": { "types": "./dist/index.d.ts", "import": "./dist/index.js" } },
              "files": ["dist"],
              "scripts": {
                "build": "tsc --strict --declaration --module nodenext --target es2022 --outDir dist index.ts",
                "prepack": "npm run build"
              },
              "peerDependencies": { "@angular/core": ">=20 <23", "@microsoft/signalr": "^10.0.0" },
              "devDependencies": { "typescript": "~5.9.3", "@angular/core": "^21.0.0", "@microsoft/signalr": "^10.0.0" }
            }
            """);
        foreach (var message in contract.Messages)
            yield return new($"angular/{ModuleName(message)}.ts", Codec(message));

        var imports = contract.Messages.Select(m =>
            $"import {{ type {m.Name}Message, validate{m.Name} }} from './{ModuleName(m)}.js';");
        yield return new("angular/message-client.ts", $$"""
            import type { Provider } from '@angular/core';
            import type { HubConnection } from '@microsoft/signalr';
            {{string.Join("\n", imports)}}

            export class MessageClient {
              constructor(private readonly connection: HubConnection) {}

            {{string.Join("\n\n", contract.Messages.Select(Client))}}
            }

            export function provideMessages(connection: HubConnection): Provider {
              return { provide: MessageClient, useFactory: () => new MessageClient(connection) };
            }
            """);

        var exports = contract.Messages.Select(m =>
            $"export {{ type {m.Name}Message, serialize{m.Name}, deserialize{m.Name} }} from './{ModuleName(m)}.js';");
        yield return new("angular/index.ts", $$"""
            {{string.Join("\n", exports)}}
            export { MessageClient, provideMessages } from './message-client.js';
            """);
    }

    private static string Codec(Message message)
    {
        var n = message.Name;
        var fields = message.Fields.Select(f =>
            $"  {f.Key}: {(f.Value switch { "integer" => "number", "object" => "Record<string, unknown>", _ => f.Value })};");
        var guards = message.Fields.Select(f =>
        {
            var field = $"data.{f.Key}";
            var check = f.Value switch
            {
                "object" => $"!{field} || typeof {field} !== 'object' || Array.isArray({field})",
                "integer" => $"typeof {field} !== 'number' || !Number.isInteger({field}) || {field} < -2147483648 || {field} > 2147483647",
                "number" => $"!Number.isFinite({field})",
                _ => $"typeof {field} !== '{f.Value}'"
            };
            return $"  if (!Object.hasOwn(data, '{f.Key}') || {check}) throw new TypeError('Invalid {n}.{f.Key}');";
        });
        return $$"""
            export interface {{n}}Message {
            {{string.Join("\n", fields)}}
            }

            export function validate{{n}}(value: unknown): {{n}}Message {
              if (!value || typeof value !== 'object' || Array.isArray(value) || Object.keys(value).length !== {{message.Fields.Count}})
                throw new TypeError('Invalid {{n}}');
              const data = value as Record<string, unknown>;
            {{string.Join("\n", guards)}}
              return value as {{n}}Message;
            }

            export function serialize{{n}}(value: {{n}}Message): string {
              return JSON.stringify(validate{{n}}(value));
            }

            export function deserialize{{n}}(json: string): {{n}}Message {
              return validate{{n}}(JSON.parse(json));
            }
            """;
    }

    private static string Client(Message message)
    {
        var n = message.Name;
        return $$"""
              send{{n}}(value: {{n}}Message): Promise<void> {
                return this.connection.invoke<void>('{{n}}', validate{{n}}(value));
              }

              on{{n}}(handler: (value: {{n}}Message) => void): () => void {
                const receive = (raw: unknown) => {
                  let value: {{n}}Message;
                  try { value = validate{{n}}(raw); } catch { return; }
                  handler(value);
                };
                this.connection.on('{{n}}', receive);
                return () => this.connection.off('{{n}}', receive);
              }
            """;
    }
}
