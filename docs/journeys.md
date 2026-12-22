# Developer journeys

## J01 — Exchange typed messages

Effort 3 days · 100% complete

A maintainer defines a contract and chooses its release version. The maintainer runs
the tool and packs both projects. Application developers install the packages,
supply their own SignalR connections, send typed messages and dispose subscriptions.
See [issue 004](issues/004-generate-message-packages.md).

## J02 — Convert Tutti packets

Effort 2 days · 100% complete

A maintainer assigns APIDs to message definitions. A .NET application installs
the generated package, decodes a datagram, handles the typed body and encodes
an outbound packet with caller-supplied metadata. See [issue 005](issues/005-ccsds-packet-codecs.md).

## J03 — Locate a generated type

Effort 1 day · 100% complete

A developer generates both projects, opens a message by its type name and
uses the same package imports after rebuilding. See [issue 006](issues/006-one-file-per-type.md).
