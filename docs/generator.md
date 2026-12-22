# Generate CCSDS and SignalR packages

The repository includes the generated [C# project](../generated/csharp/),
[Angular project](../generated/angular/) and [installable archives](../generated/packages/).
The Station contract maps command responses to APID 22 and commands to APID 100.

The example's `name` is `Station`, which gives the C# namespace and package
`Tutti.Station.Messages` and the npm package `tutti-station-messages`.
Each generated type has its own file, such as
[`CommandMessage.cs`](../generated/csharp/CommandMessage.cs) or
[`command-message.ts`](../generated/angular/command-message.ts).
Import frontend types and functions from the package root.

## C# packet conversion

For [Tutti issue 250](https://github.com/QuinntyneBrown/tutti/blob/main/docs/issues/250-station-package.md),
use `CcsdsCodec.SerializeEnvelope(apid, sequence, utcMs, node, body, pathMtu)`
and `CcsdsCodec.DeserializeEnvelope(bytes, pathMtu)` for schema 1 framing.
The body is a JSON object (`JsonElement`). This layer checks APIDs 1–22 and 100,
preserves null samples and raw signed parameters, and leaves field validation
and command authentication to the application. The typed methods below still
require a contract mapping.

Install the Station NuGet package from the local feed in `generated/packages`.
The following example creates one [schema 1 datagram](README.md#packet-layout)
and reads the typed response from its bytes.

```csharp
using Tutti.Station.Messages;

var body = new CommandResponseMessage("11111111-2222-4333-8444-555555555555", "Accepted");
var node = Guid.Parse("00112233-4455-4677-8899-aabbccddeeff");
var outgoing = new CommandResponsePacket(7, 1700000000000, node, body);
byte[] bytes = CcsdsCodec.Serialize(outgoing);
if (CcsdsCodec.Deserialize(bytes) is CommandResponsePacket reply)
    Console.WriteLine(reply.Body.Status);
```

Pass a complete datagram as a `ReadOnlySpan<byte>`. Both methods accept
`pathMtu` (default 1500, range 576–65535) and reserve 48 bytes for transport.
Catch `InvalidDataException` for invalid packets. The caller assigns the sequence
per APID and wraps from 16383 to 0. The codec preserves raw JSON for
`CommandMessage.Parameters`. Applications supply and verify the [command MAC](commands.md)
and enforce authorization. Decoding alone does not authenticate a command.

## Regenerate and pack

Use the .NET 10 SDK and Node.js 24 with npm. From the repository root, run the
following commands with fresh tool and output directories.

```sh
dotnet pack src/Tutti.Messages.Tool -o artifacts/feed
dotnet tool install Tutti.Messages.Tool --version 1.3.0 --source ./artifacts/feed --tool-path ./artifacts/bin
./artifacts/bin/tutti-messages --version
./artifacts/bin/tutti-messages examples/messages.json artifacts/station
dotnet pack artifacts/station/csharp -o artifacts/feed
(cd artifacts/station/angular && npm install && npm pack)
```

The example produces `Tutti.Station.Messages.1.4.0.nupkg` in the feed and
`tutti-station-messages-1.4.0.tgz` in the Angular directory. Install the NuGet
package with the feed as an additional package source. Install the tarball
with npm in an Angular application that uses `@microsoft/signalr` 10.
The tool writes source locally. Packing and publishing remain separate steps.
For a repository release, copy the two generated projects into `generated/csharp`
and `generated/angular`, excluding build outputs and dependencies. Place both
archives in `generated/packages` and run `npm test` to check the source and archives.

## Contract

[examples/messages.json](../examples/messages.json) models the body that
[Tutti sends on APID 22](https://github.com/QuinntyneBrown/tutti/blob/70363254a44d4de9ec14f5ccf2215d8baa68227b/backend/src/Tutti.Node/Telemetry/CommandSlot.cs#L47).
The example uses `CommandResponse` as the hub method and event name.
Applications supply a JSON SignalR hub that accepts one object per call.
The generator does not implement a UDP bridge, command signing or a hub.

- Set `name` to the package family and `version` to a stable `major.minor.patch`.
  Each component accepts 0–999999 without leading zeros. Change the version
  before releasing a new contract. Removing, adding or renaming a required
  field breaks compatibility. The tool project versions the CLI independently.
- Optionally set `apids` to a map such as `{"CommandResponse":22}`. Each key
  matches one message name exactly. IDs must be distinct integers in 1–22 or
  100. The name `Ccsds` (any casing) is reserved for the packet base type. Unmapped messages
  retain their JSON and SignalR APIs. The C# codec rejects unmapped IDs.
- Set `messages` to an object with 1–256 entries. Each entry maps a message name to
  0–64 required fields. Types are `string`, `boolean`, `integer` (signed 32-bit)
  `number` (finite double) and `object` (a JSON object represented by
  `JsonElement` or `Record<string, unknown>`). Declared fields reject nulls
  and arrays. Object contents have no additional typed schema.
- Use ASCII letters and digits, up to 64 characters. Start contract and message
  names with uppercase letters and field names with lowercase letters. Names
  within a scope must be unique ignoring case. Avoid `constructor`, C# record
  member names and the enclosing record name. The [domain rules](../src/Tutti.Messages.Core/Domain/Contract.cs)
  list reserved names.
- Supply at most 1 MiB of UTF-8 JSON with unique keys. Errors go to stderr with
  exit code 1. Each run requires a new destination.

## C# application

Supply a `HubConnection` and keep the subscription alive while receiving events.

```csharp
using Tutti.Station.Messages;

var client = new MessageClient(connection);
using var subscription = client.OnCommandResponse(message => Console.WriteLine(message.Status));
await connection.StartAsync();
var value = new CommandResponseMessage("11111111-2222-4333-8444-555555555555", "Accepted");
var json = MessageJson.SerializeCommandResponse(value);
await client.SendCommandResponseAsync(MessageJson.DeserializeCommandResponse(json));
```

## Angular application

Register `provideMessages(connection)` from `tutti-station-messages` in the
application providers. In an Angular injection context, obtain the client and
register cleanup. Start the connection before sending.

```ts
import { DestroyRef, inject } from '@angular/core';
import { MessageClient } from 'tutti-station-messages';

const client = inject(MessageClient);
const unsubscribe = client.onCommandResponse(message => console.log(message.status));
inject(DestroyRef).onDestroy(unsubscribe);
```

```ts
await client.sendCommandResponse({ id: '11111111-2222-4333-8444-555555555555', status: 'Accepted' });
```

The package also exports `serializeCommandResponse` and `deserializeCommandResponse`.
Both clients ignore invalid inbound events. Applications own authentication,
reconnection and shutdown. Hubs enforce authorization.

Run `npm test` at the repository root to build and install both packages and
exercise them against a loopback hub. The test needs NuGet and npm access.
See the [requirements](specs/L2.md) and [design](detailed-designs/messages/generate-packages/README.md).
