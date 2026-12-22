# Commands

Send one [APID 100 packet](README.md#packet-layout) to the node. Use exactly five JSON fields as shown below. Both `operator` and `command` must match `[A-Za-z0-9_-]{1,64}`. Give each new request a nonzero UUID.

## Signing example

Configure `Tutti:Telemetry:Operators:<operator>:KeyVariable` with the name of an environment variable containing a Base64-encoded random 32-byte key. Add permitted command names to that operator’s `Commands` list. No operators have access by default.

Compute `mac` as Base64 of HMAC-SHA256 with the decoded key over these eight UTF-8 lines. Use LF separators and no final newline. Keep the raw `parameters` JSON byte-for-byte intact. Use lowercase dashed UUIDs and decimal numbers.

```text
tutti-command-v1
00112233-4455-4677-8899-aabbccddeeff
7
1700000000000
station
11111111-2222-4333-8444-555555555555
ProbeAgents
{}
```

The lines give the protocol tag, target UUID, sequence, UTC milliseconds, operator, request ID, command and parameters. For this offline example only, use the 32 consecutive bytes 0x00 through 0x1f as the key.

Append the single-line JSON immediately after these 31 header bytes (hex). The fixed timestamp will expire on a live node.

```text
18 64 c0 07 00 b7 01 00 00 01 8b cf e5 68 00 00 11 22 33 44 55 46 77 88 99 aa bb cc dd ee ff
```

```json
{"operator":"station","id":"11111111-2222-4333-8444-555555555555","command":"ProbeAgents","parameters":{},"mac":"JgDGtIiYuXJM0kfkm3KDUnSGmj/Y+M/+xUEujkMcFxE="}
```

## Parameters

Send an object containing only the listed fields. A dash means `{}`. Use nonzero UUIDs for job and network IDs.

| Command name | Parameter | Description |
| --- | --- | --- |
| StopNode | — | Temporarily halt job admission and requeue running jobs |
| StartNode | — | Resume job admission after a temporary supervisor stop |
| ProbeAgents | — | Re-probe installed agent CLIs and refresh availability |
| UpdateSettings | settings | Partial owner node settings patch object |
| CreateFactory | name | Display name for the newly created factory |
| Connect | networkId | Target provisioned factory UUID to join |
| Disconnect | networkId | Active factory UUID to confirm leaving |
| Disconnect | mode | Running job handling mode: Requeue or Cancel |
| RotateSecret | networkId | Active factory UUID whose secret rotates |
| SubmitJob | draft | Owner job draft object without callbacks |
| PickUpJob | jobId | Queued job UUID to claim on this node |
| CancelJob | jobId | Locally submitted active job UUID to cancel |
| RetryJob | jobId | Locally submitted failed or cancelled job UUID |
| RetryCallback | jobId | Locally submitted job UUID with failed callback |

- `UpdateSettings` takes a nonempty [settings patch](https://github.com/QuinntyneBrown/tutti/blob/70363254a44d4de9ec14f5ccf2215d8baa68227b/backend/src/Tutti.Node/Settings/NodeSettings.cs) such as `{"settings":{"accepting":false}}`.
- `SubmitJob` requires `kind`, `title` and `prompt` inside [draft](https://github.com/QuinntyneBrown/tutti/blob/70363254a44d4de9ec14f5ccf2215d8baa68227b/backend/src/Tutti.Node/Jobs/JobDraftParser.cs). For example, `{"draft":{"kind":"Custom","title":"Greeting","prompt":"Say hello."}}`. Publishing requires a repository.
- `Connect` looks up the join code locally through `Tutti:Telemetry:Networks:<networkId>`. Its value names an environment variable. Keep join codes off the wire. `Disconnect` leaves the factory and clears the local ledger.

## Responses

APID 22 echoes the request ID to the sender. A successful exchange produces two separate bodies.

```json
{"id":"11111111-2222-4333-8444-555555555555","status":"Accepted"}
```

```json
{"id":"11111111-2222-4333-8444-555555555555","status":"Completed"}
```

| Stage | Status and meaning |
| --- | --- |
| Admission | `Accepted` reserves the node’s single command slot. |
| Completion | `Completed`, `Failed`, `Cancelled` or `TimedOut` describes the handler outcome. Job execution has its own [result](telemetry.md#19-result). |
| Immediate rejection | `Invalid` for bad fields or parameters, `Unauthorized` for failed authentication, `Expired` for clock difference over 30 seconds. |
| Immediate rejection | `Unavailable` for journal failure, `Duplicate` for a recorded ID, `Forbidden` for missing permission, `Busy` for an occupied slot. |

The node ignores requests without a usable ID. It records fresh authenticated IDs across restarts before checking permission, slot availability and operation parameters. Even a `Busy` reply consumes the ID. After a lost reply, check [command state](telemetry.md#20-command) and the operation’s effects before issuing a new ID. A duplicate request cannot recover the original reply.

`CommandTimeoutSeconds` defaults to 30. Timeout requests cancellation. The slot stays occupied until the handler returns, and a claimed job can continue.
