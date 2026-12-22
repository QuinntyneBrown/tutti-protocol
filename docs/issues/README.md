# Protocol issues

Run `npm run issues` from the repository root and visit [the viewer](http://127.0.0.1:4321).
If that port is busy, run `PORT=4322 npm run issues` and use port 4322.
You can also open `tools/issues-viewer/index.html` from disk and select the repository folder.

Copy `TEMPLATE.md` to the next consecutive `NNN-short-slug.md` and match the number in the title.
Never reuse a number. Keep the metadata line intact. Use Open or Completed for status,
Slice or Epic for type, a journey code or n/a, and an effort estimate in days.
The viewer counts Markdown checkboxes. Edit and commit the Markdown to update an issue.

- [004 — Generate SignalR message packages](004-generate-message-packages.md) · Completed
- [005 — Generate C# CCSDS packet codecs](005-ccsds-packet-codecs.md) · Completed
- [006 — Generate one file per type](006-one-file-per-type.md) · Completed
- [007 — Generate kebab-case frontend filenames](007-kebab-case-frontend.md) · Completed
- [008 — Copy project skills into Claude](008-copy-claude-skills.md) · Completed
