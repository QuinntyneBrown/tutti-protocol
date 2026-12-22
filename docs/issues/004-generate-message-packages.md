# 004 — Generate SignalR message packages

**Status:** Completed · **Type:** Slice · **Journey:** J01 · **Effort:** 3 days

## Goal

Give .NET and Angular applications matching messages and SignalR calls from one JSON file.

## Approach

Build a versioned .NET tool with separate contract rules, generation workflow and output adapters. Check the APID 22 example against Tutti's CommandSlot.

## Verification

- [x] Define [input](../specs/L2.md#l2-001-read-definitions), [JSON](../specs/L2.md#l2-002-exchange-json), [SignalR](../specs/L2.md#l2-003-use-signalr), [packages](../specs/L2.md#l2-004-package-releases) and [limits](../specs/L2.md#l2-005-bound-generation).
- [x] Record [J01](../journeys.md).
- [x] N/A — no screen to design in Magic Patterns.
- [x] N/A — no HTML states to mock.
- [x] N/A — no visual components or tokens.
- [x] Review the [design](../detailed-designs/messages/generate-packages/README.md).
- [x] Run failing acceptance tests and implement through green.
- [x] Verify both packages and close the issue.
