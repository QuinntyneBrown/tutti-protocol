# Telemetry

[Packet layout](README.md#packet-layout) · [Commands and replies](commands.md)

## State body

APIDs 1–20 share this envelope. Here is one APID 12 packet body.

```json
{"cycle":2,"capturedMs":1700000000050,"sampledMs":1700000000050,"ageMs":0,"stale":false,"data":{"missed":0,"dropped":0,"errors":0,"sent":20,"periodMs":50,"groups":20,"pathMtu":1500}}
```

Group packets by node and cycle. Each table below lists fields inside `data` for that APID. Machine samples refresh every second and work samples every 250 ms. Both expire after three seconds. A missing sample has null `sampledMs`, `ageMs` and `data`, with `stale` set to true. Rates can be null until two readings are available.

| Field | Meaning |
| --- | --- |
| `cycle` | Monotonic cyclic publish counter |
| `capturedMs` | Capture timestamp in Unix milliseconds UTC |
| `sampledMs` | Source sample timestamp in Unix milliseconds UTC |
| `ageMs` | Elapsed age since sample in milliseconds |
| `stale` | True when sample is missing or expired |
| `data` | Payload object for the state group |

## 1 Identity

| Field | Meaning |
| --- | --- |
| `nodeId` | Unique node UUID |
| `name` | Owner-configured node display name |
| `version` | Node software version string |
| `os` | Operating system description |
| `osArch` | Operating system processor architecture |
| `processArch` | Running process processor architecture |
| `framework` | .NET runtime framework description |
| `is64BitProcess` | True when node runs 64-bit process |
| `is64BitOperatingSystem` | True when host uses 64-bit OS |

## 2 Lifecycle

| Field | Meaning |
| --- | --- |
| `ready` | True when node can accept jobs |
| `blocker` | Active readiness blocker code or null |
| `storage` | Local storage health status |
| `accepting` | True when owner consents to jobs |
| `slots` | Maximum concurrent job slots |
| `running` | Currently executing local job count |
| `claiming` | Local jobs awaiting claim confirmation |
| `free` | Available job slots on this node |
| `installed` | Number of installed agent CLIs |
| `consented` | True when owner consent timestamp exists |
| `retentionDays` | Ledger history retention window in days |
| `startedMs` | Process start time in Unix milliseconds |
| `uptimeMs` | Process uptime in milliseconds |
| `hostUptimeMs` | Host operating system uptime in milliseconds |

## 3 Process

| Field | Meaning |
| --- | --- |
| `pid` | Operating system process identifier |
| `processName` | Operating system process name |
| `threads` | Active OS thread count |
| `handles` | Open OS handle count or null |
| `workingSet64` | Resident working set in bytes |
| `peakWorkingSet64` | Peak resident working set in bytes |
| `privateMemorySize64` | Private committed memory in bytes |
| `virtualMemorySize64` | Virtual address space size in bytes |
| `peakVirtualMemorySize64` | Peak virtual memory size in bytes |
| `pagedMemorySize64` | Paged memory size in bytes |
| `peakPagedMemorySize64` | Peak paged memory size in bytes |

## 4 CPU

| Field | Meaning |
| --- | --- |
| `cores` | Logical CPU core count |
| `hostPercent` | Host CPU utilization percent or null |
| `processPercent` | Process CPU utilization percent or null |
| `cpuMs` | Cumulative process CPU time in milliseconds |
| `userMs` | Cumulative user-mode CPU time in milliseconds |
| `kernelMs` | Cumulative kernel-mode CPU time in milliseconds |
| `threads` | Available worker threads in thread pool |
| `ports` | Available completion port threads in pool |
| `threadCount` | Active thread pool thread count |
| `pendingWorkItemCount` | Queued thread pool work item count |
| `completedWorkItemCount` | Cumulative completed thread pool work items |

## 5 Memory

| Field | Meaning |
| --- | --- |
| `workingBytes` | Process working set memory in bytes |
| `totalAvailableMemoryBytes` | Total memory available to GC in bytes |
| `memoryLoadBytes` | Current system memory load in bytes |
| `highMemoryLoadThresholdBytes` | High memory pressure threshold in bytes |
| `totalCommittedBytes` | Total GC committed memory in bytes |
| `heapSizeBytes` | Managed GC heap size in bytes |
| `fragmentedBytes` | Managed GC heap fragmentation in bytes |
| `managedBytes` | Currently allocated managed memory in bytes |
| `allocatedBytes` | Cumulative managed bytes allocated since start |
| `headroomBytes` | Remaining available memory headroom in bytes |

## 6 Runtime

| Field | Meaning |
| --- | --- |
| `isServerGC` | True when server garbage collector active |
| `latency` | Active GC latency mode name |
| `maxGeneration` | Highest supported GC generation index |
| `gen0` | Generation 0 garbage collection count |
| `gen1` | Generation 1 garbage collection count |
| `gen2` | Generation 2 garbage collection count |
| `pauseTimePercentage` | Percent of time spent in GC pauses |
| `pinnedObjectsCount` | Currently pinned managed object count |
| `finalizationPendingCount` | Objects waiting for finalization count |
| `promotedBytes` | Bytes promoted during last collection |
| `index` | Last garbage collection sequence index |
| `generation` | Generation collected by last GC |
| `concurrent` | True when last GC ran concurrently |
| `compacted` | True when last GC compacted heap |
| `pauseMs` | Total cumulative GC pause time in milliseconds |

## 7 Disk

| Field | Meaning |
| --- | --- |
| `availableBytes` | Free space available to user in bytes |
| `totalBytes` | Total volume capacity in bytes |
| `freeBytes` | Total free volume space in bytes |
| `usedPercent` | Disk volume utilization percent or null |
| `readBytes` | Cumulative process bytes read from disk |
| `writtenBytes` | Cumulative process bytes written to disk |
| `readBytesPerSecond` | Process disk read throughput in bytes/second |
| `writeBytesPerSecond` | Process disk write throughput in bytes/second |

## 8 Interfaces

Read one interface per cycle. The item is null when count is zero. Some platforms return only id, name and state.

| Field | Meaning |
| --- | --- |
| `count` | Total discovered host network interface count |
| `item.id` | Rotating interface OS identifier |
| `item.name` | Rotating interface display name |
| `item.type` | Rotating interface media type |
| `item.state` | Rotating interface operational link state |
| `item.speedBps` | Rotating interface link speed in bits/second |
| `item.mesh` | True when interface carries mesh traffic |
| `item.addresses` | Up to six unicast IP addresses |
| `item.addressCount` | Total unicast IP address count |
| `item.rxBytes` | Cumulative received bytes on interface |
| `item.txBytes` | Cumulative transmitted bytes on interface |
| `item.rxBytesPerSecond` | Receive throughput in bytes per second |
| `item.txBytesPerSecond` | Transmit throughput in bytes per second |
| `item.rxErrors` | Cumulative receive error packet count |
| `item.rxDropped` | Cumulative discarded receive packet count |
| `item.rxPackets` | Cumulative received packet count |
| `item.txErrors` | Cumulative transmit error packet count |
| `item.txDropped` | Cumulative discarded transmit packet count |
| `item.lossPercent` | Local receive error and discard percent |

## 9 Membership

| Field | Meaning |
| --- | --- |
| `factoryId` | Current factory UUID or null |
| `factoryName` | Current factory display name or null |
| `epoch` | Current factory secret rotation epoch |
| `joined` | True when node belongs to factory |
| `mode` | Mesh interface selection mode |
| `group` | Mesh multicast IP address |
| `multicastPort` | Mesh multicast UDP port number |
| `unicastPort` | Mesh unicast UDP port number |
| `interfaceCount` | Number of active mesh interfaces |
| `peerCount` | Total known factory peer count |
| `online` | Currently online factory peer count |
| `faulted` | True when mesh selection reported error |

## 10 Peers

Read one peer per cycle. The item is null when count is zero.

| Field | Meaning |
| --- | --- |
| `count` | Total known factory peer count |
| `item.nodeId` | Rotating peer node UUID |
| `item.name` | Rotating peer display name |
| `item.status` | Rotating peer liveness status |
| `item.address` | Rotating peer unicast IP address |
| `item.port` | Rotating peer unicast UDP port |
| `item.protocolVersion` | Rotating peer mesh protocol version |
| `item.totalSlots` | Rotating peer total job slots |
| `item.freeSlots` | Rotating peer free job slots |
| `item.accepting` | True when rotating peer accepts jobs |
| `item.clockSkew` | True when peer clock skew detected |
| `item.unreachable` | True when directed sends failed |
| `item.cpu` | Rotating peer CPU utilization percent |
| `item.latencyMs` | Rotating peer round-trip latency in milliseconds |
| `item.running` | Rotating peer running job count |
| `item.lastSeenMs` | Peer last contact in Unix milliseconds |
| `item.silenceMs` | Elapsed time since last contact in milliseconds |

## 11 Transport

| Field | Meaning |
| --- | --- |
| `sent` | Cumulative mesh datagrams sent |
| `received` | Cumulative mesh datagrams received |
| `rejected` | Cumulative rejected mesh datagrams |
| `sentPerSecond` | Mesh datagram send rate per second |
| `receivedPerSecond` | Mesh datagram receive rate per second |
| `authFailures` | Mesh datagrams rejected for bad authentication |
| `maxDatagram` | Maximum mesh datagram size in bytes |
| `publisherEnabled` | True when telemetry destination is configured |
| `listenerEnabled` | True when command listener is configured |

## 12 Publisher

| Field | Meaning |
| --- | --- |
| `missed` | Skipped 50 ms publish tick count |
| `dropped` | Locally dropped telemetry packet count |
| `errors` | Telemetry socket transmit error count |
| `sent` | Successfully transmitted telemetry packet count |
| `periodMs` | Configured publish interval in milliseconds |
| `groups` | Total cyclic state message group count |
| `pathMtu` | Configured network path MTU in bytes |

## 13 Queue

| Field | Meaning |
| --- | --- |
| `total` | Total jobs across all statuses |
| `blocked` | Jobs waiting on upstream dependencies |
| `queued` | Jobs queued and ready to claim |
| `running` | Jobs currently running across factory |
| `succeeded` | Jobs completed with success outcome |
| `failed` | Jobs completed with failure outcome |
| `cancelled` | Jobs ended by cancellation |
| `localRunning` | Jobs currently running on this node |
| `localClaiming` | Jobs currently being claimed here |
| `claimConflicts` | Cumulative job claim conflicts lost |
| `oldestQueuedMs` | Oldest queued job creation in Unix milliseconds |

## 14 Job

Running jobs rotate across samples. Match Job, Progress, Timing and Result by `jobId` and `attemptId`. An attempt ID joins the claim origin UUID (32 hex digits) and decimal ledger sequence with a hyphen.

| Field | Meaning |
| --- | --- |
| `attemptId` | Claim origin and ledger sequence identifying this attempt |
| `active` | True when this node runs job |
| `jobId` | Active job UUID or null |
| `attempt` | Current 1-based job attempt number |
| `maxAttempts` | Maximum allowed attempts for active job |
| `title` | Active job title or null |
| `kind` | Active job work kind or null |
| `priority` | Active job scheduling priority or null |
| `status` | Active job ledger status or null |
| `repository` | Repository URL without credentials, query or fragment |
| `branch` | Active job output branch or null |
| `targetRef` | Active job target git ref |
| `cancelRequested` | True when job cancellation was requested |
| `clientName` | Submitting client name or null |
| `retryOf` | Original job UUID when retried |

## 15 Workflow

| Field | Meaning |
| --- | --- |
| `cardId` | Workflow card number for this job or generator |
| `parentJobId` | Generator job UUID for a generated task |
| `taskStage` | Current generated task processing stage |
| `totalRuns` | Total recent workflow run count |
| `activeRuns` | Currently queued or running workflow count |
| `reviewRuns` | Workflow runs awaiting human review |
| `failedRuns` | Workflow runs in failed state |
| `activeWorkflowId` | Active workflow run UUID or null |
| `activeWorkflowTitle` | Active workflow run title or null |
| `activeWorkflowStatus` | Active workflow run status or null |
| `activeWorkflowJobCount` | Job count in active workflow run |

## 16 Agent

| Field | Meaning |
| --- | --- |
| `installedCount` | Installed agent CLI count |
| `profileCount` | Total configured agent profile count |
| `healthy` | True when usable agents are healthy |
| `activeAgent` | Profile selected by the worker for this attempt |
| `activeModel` | Configured default model name or null |
| `degradedReason` | Agent degradation reason or null |

## 17 Progress

| Field | Meaning |
| --- | --- |
| `attemptId` | Attempt responsible for these progress measurements |
| `active` | True when active job is progressing |
| `jobId` | Active job UUID or null |
| `stage` | Current job stage or kind |
| `activeTask` | Current active job title or task |
| `outputLines` | Output lines emitted during this attempt |
| `outputBytes` | UTF-8 output bytes this attempt, excluding timestamps and separators |
| `lastOutputAgeMs` | Elapsed time since last output in milliseconds |
| `lastHeartbeatAgeMs` | Elapsed time since last heartbeat in milliseconds |

## 18 Timing

| Field | Meaning |
| --- | --- |
| `jobId` | Running job UUID or last local completion |
| `attemptId` | Claim identifier for the timed attempt |
| `queuedMs` | Submission or requeue time in Unix milliseconds |
| `claimedMs` | Claim time in Unix milliseconds |
| `preparationMs` | Time between claim and agent start in milliseconds |
| `active` | True when timing reflects running job |
| `queueDelayMs` | Time queued before this claim in milliseconds |
| `elapsedMs` | Elapsed time of running job in milliseconds |
| `retries` | Prior attempt count on tracked job |
| `lastDurationMs` | Last finished job duration in milliseconds |
| `completedCount` | Total finished job runs recorded |
| `avgDurationMs` | Mean completed job duration in milliseconds |
| `createdMs` | Active job creation in Unix milliseconds |
| `startedMs` | Active job start in Unix milliseconds |

## 19 Result

The most recent local result stays visible while idle. Artifact IDs rotate across samples.

| Field | Meaning |
| --- | --- |
| `attemptId` | Final attempt claim identifier |
| `artifactId` | Rotating UUID covering every published artifact |
| `artifactBytes` | Total published artifact size in bytes |
| `hasResult` | True when last finished result exists |
| `jobId` | Last finished job UUID or null |
| `attempt` | Final attempt count of last job |
| `outcome` | Terminal status of last finished job |
| `exitCode` | Process exit code of last job |
| `finalDurationMs` | Total duration of last job in milliseconds |
| `completedMs` | Completion time in Unix milliseconds UTC |
| `branch` | Pushed git branch of last job |
| `headCommit` | Head git commit hash of last job |
| `artifactCount` | Published artifact count for last job |
| `artifacts` | Up to six published artifact filenames |
| `reason` | Terminal failure or cancellation reason |
| `succeededTotal` | Cumulative succeeded job count |
| `failedTotal` | Cumulative failed job count |
| `cancelledTotal` | Cumulative cancelled job count |

## 20 Command

This snapshot shows the current or last accepted command. Immediate rejections go only to the sender on APID 22.

| Field | Meaning |
| --- | --- |
| `hasCommand` | True when any command was accepted |
| `id` | Current or last command UUID |
| `command` | Current or last telecommand name |
| `status` | Current or last command execution status |
| `acceptedMs` | Command acceptance time in Unix milliseconds |
| `finishedMs` | Command completion time in Unix milliseconds |
| `active` | True while command holds execution slot |
| `durationMs` | Command elapsed or final duration in milliseconds |

## 21 FailureEvent

Read these fields directly from the JSON body. Tutti sends one event when a fault begins. The same fault after recovery gets a new `eventId`. There is no periodic replay.

| Field | Meaning |
| --- | --- |
| `eventType` | Failure kind: JobFailed, NodeFailed, NetworkFailed, CommandFailed |
| `eventId` | Unique UUID for this failure occurrence |
| `utcMs` | Failure detection time in Unix milliseconds UTC |
| `nodeId` | Originating node UUID |
| `operation` | Subsystem or operation experiencing failure |
| `jobId` | Related job UUID or null |
| `commandId` | Related command UUID or null |
| `ledgerSequence` | Local ledger sequence of the failed attempt or null |
| `networkId` | Target or current factory UUID or null |
| `peerId` | Unreachable peer UUID or null |
| `severity` | Failure severity level text |
| `errorCode` | Machine-readable failure classification code |
| `reason` | Redacted human-readable failure description |

## 22 CommandResponse

Read these fields directly from the JSON body. See [response statuses](commands.md#responses).

| Field | Meaning |
| --- | --- |
| `id` | Echoed request command UUID |
| `status` | Admission or terminal command outcome status |
