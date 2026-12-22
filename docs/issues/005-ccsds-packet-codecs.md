# 005 — Generate C# CCSDS packet codecs

**Status:** Completed · **Type:** Slice · **Journey:** J02 · **Effort:** 2 days

## Goal

Convert Tutti CCSDS datagrams to typed C# packets and back through the generated NuGet library.

## Approach

Map message definitions to APIDs and generate schema 1 framing. Check the wire format against Tutti's SpacePacket and the documented command example.

## Verification

- [x] Specify [mapping](../specs/L2.md#l2-006-map-packet-types), [encoding](../specs/L2.md#l2-007-encode-packets) and [decoding](../specs/L2.md#l2-008-decode-packets).
- [x] Record [J02](../journeys.md).
- [x] N/A — no screens for Magic Patterns.
- [x] N/A — no HTML states.
- [x] N/A — no design system changes.
- [x] Review the [design](../detailed-designs/messages/convert-packets/README.md).
- [x] Test installed packages from failing examples through green.
- [x] Verify [checked-in packages](../specs/L2.md#l2-009-include-generated-packages) and protocol examples and close J02.
