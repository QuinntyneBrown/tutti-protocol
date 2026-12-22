# Tutti protocol

One UDP datagram carries one CCSDS Space Packet. The application process identifier (APID) tells the receiver how to read the JSON body.

| Sender → receiver | APID | Message |
| --- | --- | --- |
| Tutti → Mission Control | 1–20 | [State](telemetry.md) every 50 ms per group |
| Tutti → Mission Control | 21 | [Failure event](telemetry.md#21-failureevent) once per occurrence |
| Mission Control → Tutti | 100 | [Signed command](commands.md) for one node |
| Tutti → command sender | 22 | [Command response](commands.md#responses) for one request ID |

[Tutti’s node](https://github.com/QuinntyneBrown/tutti/tree/70363254a44d4de9ec14f5ccf2215d8baa68227b/backend/src/Tutti.Node/Telemetry) implements schema 1. Mission Control is the intended station here. Its [current design](https://github.com/QuinntyneBrown/tutti-mission-control/blob/cf2e1066f65d7554cc7136ce84b23832e7a911c1/docs/detailed-designs/execution/run-work/README.md) uses a connector and local HTTP API. This reference describes the UDP interface available to that station.

## Routing

On the node, set `Tutti:Telemetry:Destination` to the station’s numeric IP and port for state and events. Set `Tutti:Telemetry:Listen` to the node’s local IP and port for commands. Both default to unset. Use the same address family. Read replies on the socket that sent the command.

Use a protected network. Packets travel in clear text. Only commands carry a MAC. UDP can lose, duplicate or reorder messages.

## Packet layout

Offsets start at zero. Integers use big-endian byte order.

| Bytes | Value |
| --- | --- |
| 0–1 | Version 0, type bit, secondary header present, 11-bit APID. Use 0x0800 OR APID for telemetry including replies, or 0x1864 for commands. |
| 2–3 | 0xC000 OR sequence. Each APID counts independently from 0 through 16383 and wraps. |
| 4–5 | Datagram payload size in bytes minus 7, counting the entire space packet as the UDP payload. |
| 6 | Tutti schema version 1 |
| 7–14 | Signed Unix time in UTC milliseconds |
| 15–30 | Nonzero node UUID in network order, identifying the command target or telemetry source |
| 31 onward | One UTF-8 JSON object with unique property names |

The packet must fit in `PathMtu - 48` bytes. At the default MTU of 1500 that leaves 1452 bytes for the packet and 1421 for JSON. Tutti drops oversized packets. It ignores malformed packets and commands addressed to another node.

## Issue viewer

Run `npm run issues` with Node.js and open [the local viewer](http://127.0.0.1:4321).
No dependency installation is needed. See [issue conventions](docs/issues/README.md)
and [project skills](.agents/skills/).
