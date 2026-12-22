# Generate message packages

## Overview

A contract names the messages that applications exchange through a SignalR hub. Each message maps field names to scalar types. A release pairs two packages built from the same contract. The .NET tool converts one local contract into C# and Angular projects. The hub belongs to the host application. The exchange carries JSON bodies and leaves the CCSDS datagram interface unchanged.

## Description

- The command line adapter reads up to 1 MiB plus one detection byte. It rejects existing destinations and moves a completed sibling directory into place. An error leaves the destination untouched.
- The JSON adapter rejects unknown and duplicate keys. The domain model `Contract` checks names, counts, release components and scalar types. Contract and message names start with uppercase ASCII letters. Fields start with lowercase letters. Remaining characters are ASCII letters or digits.
- The application service `Generate` accepts a validated contract and calls each `IEmitter`. The domain and application layers have no file, template or SignalR dependencies.
- `CSharpEmitter` writes a .NET project and records with explicit JSON field names. `AngularEmitter` writes a TypeScript project with ES modules, declarations and an Angular provider. Both derive package identities from the contract name. The tool assembly carries its own version.
- The generated `MessageClient` uses a caller-owned connection. Each send validates the object before transmission. Each subscription checks incoming JSON before invoking the callback. Disposal removes only that registration. The host supplies credentials and the hub enforces authorization.

Each emitter returns a separate `FileOutput` per type. C# filenames match the type name. `CSharpEmitter` separates records, `MessageJson` and `MessageClient`. `PacketEmitter` separates [packet types](../convert-packets/README.md), including the internal `RawObjectConverter`. Contract validation rejects case-insensitive filename collisions before emission.

`AngularEmitter` groups each interface with its validation and JSON functions. The emitter applies `JsonNamingPolicy.KebabCaseLower` to each message type name for both source filenames and module references. `message-client.ts` imports those modules directly and exports the provider. The `index.ts` entry point re-exports public types and functions while keeping validators internal to the package.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-001` | `L1-001` | The tool shall accept a JSON path and a new output directory and validate the entire contract before generation. |
| `L2-002` | `L1-002` | Both packages shall provide typed messages and JSON codecs that preserve field names and enforce required scalar values. |
| `L2-003` | `L1-002` | Each client shall send one object per named SignalR method and return a removable subscription for the matching event. |
| `L2-004` | `L1-003` | The tool shall emit packable C# and Angular projects with the same explicit release version. |
| `L2-005` | `L1-004` | The tool shall bound input, preserve existing paths and produce deterministic source without exposing input contents in diagnostics. |
| `L2-010` | `L1-003` | The generator shall place each C# and TypeScript type in its own source file named after the type. |

## Diagrams

The maintainer supplies a contract. Applications use the resulting packages with an external hub.

![System context](diagrams/c4-context.png)

The CLI produces two projects that the release process builds separately.

![Package containers](diagrams/c4-container.png)

The application depends on an emitter interface. Adapters implement each language target.

![Tool components](diagrams/c4-component.png)

A contract owns the messages that both emitters consume.

![Contract and generation types](diagrams/class.png)

Generation validates the entire contract before staging output. A failure stops publication.

![Generation sequence](diagrams/generate.png)

Either application sends a typed object. The hub routes it to an active subscription.

![SignalR exchange](diagrams/exchange.png)
