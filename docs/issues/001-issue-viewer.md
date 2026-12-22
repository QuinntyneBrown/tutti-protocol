# 001 — Browse protocol issues locally

**Status:** Completed · **Type:** Slice · **Journey:** n/a · **Effort:** n/a

## Goal

Contributors can browse tracked issues from a fresh clone with Node.js.

## Approach

Copy Mission Control’s project skills and use the bundled viewer with its design tokens.
Serve the issue list on loopback and keep the source records in Markdown.

## Verification

- [x] Compare the copied skills with the source repository.
- [x] Check the page, stylesheet and issue list with `npm test`.
- [x] Start the viewer and confirm this issue appears in the API.
