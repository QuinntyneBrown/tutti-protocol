# 006 — Generate one file per type

**Status:** Completed · **Type:** Slice · **Journey:** J03 · **Effort:** 1 day

## Goal

Developers can locate a generated type by its name in both packages while keeping existing imports.

## Approach

Split the C# and Angular emitters' output, preserve the public APIs and refresh both Station projects and archives.

## Verification

- [x] Specify [L2-010](../specs/L2.md#l2-010-generate-one-file-per-type).
- [x] Record [J03](../journeys.md).
- [x] N/A — no screens for Magic Patterns.
- [x] N/A — no HTML states.
- [x] N/A — no visual components.
- [x] Update the [package design](../detailed-designs/messages/generate-packages/README.md).
- [x] Verify file layouts and installed APIs through acceptance tests.
- [x] Refresh the checked-in packages and close the journey.
