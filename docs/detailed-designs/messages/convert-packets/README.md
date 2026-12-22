# Convert Tutti packets

## Overview

A Tutti datagram carries one CCSDS Space Packet. An application process identifier (APID) selects the message definition for its JSON body. A .NET application reads the packet as a record with typed fields. The same record supplies the header and body for an outbound datagram.

## Description

- `ContractReader` reads the optional `apids` object. `Contract.Validate` checks names and unique routes. `CSharpEmitter` delegates packet source generation to `PacketEmitter` for mapped contracts.
- `CcsdsPacket` carries a sequence, UTC milliseconds and a node UUID. Each derived record fixes its APID and adds the matching message body. The caller assigns sequence numbers per APID and wraps after 16383.
- `CcsdsCodec.Serialize` writes a [schema 1 header](../../../README.md#packet-layout) and a UTF-8 object. Object fields use `JsonElement` to preserve raw parameters for commands. The application owns MAC creation and verification, destination checks and authorization.
- `CcsdsCodec.Deserialize` checks packet size, length, flags, schema and node before dispatch. The APID selects the record constructor and strict JSON body decoder. Invalid datagrams raise `InvalidDataException`. The default 1500-byte path MTU leaves 1452 bytes for the packet.
- The package performs no socket I/O. The Angular library represents object fields as string-keyed objects and keeps SignalR as its transport.

The repository stores both Station projects and their archives under `generated`. The acceptance suite regenerates the projects and installs the archives in isolated consumers.

## Requirements

| L2 ID | Refines (L1) | Requirement |
|-------|--------------|-------------|
| `L2-006` | `L1-001` | The tool shall accept an optional apids map from defined message names to unique Tutti application process identifiers. |
| `L2-007` | `L1-002` | The generated C# codec shall serialize typed packets to Tutti schema 1 CCSDS datagrams. |
| `L2-008` | `L1-002` | The generated C# codec shall dispatch a complete byte span by APID and return a typed packet or reject the datagram. |
| `L2-009` | `L1-003` | The repository shall include generated Station C# and Angular projects and their installable NuGet and npm archives. |

## Diagrams

A maintainer defines routes for exchanges between an application and a Tutti node.

![System context](diagrams/c4-context.png)

The application loads the generated library and owns the UDP socket.

![Containers](diagrams/c4-container.png)

The tool checks routes before emitting packet source.

![Generator components](diagrams/c4-component.png)

Each packet subtype binds a body type to one APID.

![Packet types](diagrams/class.png)

The encoder validates metadata and payload size before returning a datagram.

![Encode a packet](diagrams/encode.png)

The decoder rejects invalid frames before dispatching the body.

![Decode a packet](diagrams/decode.png)
