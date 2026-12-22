# 007 — Generate kebab-case frontend filenames

**Status:** Completed · **Type:** Slice · **Journey:** J03 · **Effort:** 1 day

## Goal

Locate each TypeScript type in a separate kebab-case file without changing public imports.

## Approach

Use the same filename conversion for Angular files and module references. Preserve C# filenames and rebuild the Station packages.

## Verification

- [x] Refine [L2-010](../specs/L2.md#l2-010-generate-one-file-per-type).
- [x] Update [J03](../journeys.md#j03--locate-a-generated-type).
- [x] N/A — no screens to design.
- [x] N/A — no HTML states to mock.
- [x] N/A — no visual components.
- [x] Update the [package design](../detailed-designs/messages/generate-packages/README.md).
- [x] Test one type per file and package imports.
- [x] Verify the refreshed packages and close J03.
