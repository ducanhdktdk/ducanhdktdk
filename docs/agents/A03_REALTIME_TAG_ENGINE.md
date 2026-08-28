# Agent A03 - Realtime Tag Engine

## Mission

Build the polling and realtime tag cache layer.

## Must follow

- UI must not read PLC directly.
- All PLC read/write must go through `IPlcDriver`.
- Work mainly in Core/Application service area. If a new project is needed, propose it first.

## Scope

- Load active tag definitions.
- Poll tags by interval/group.
- Cache latest `TagValue`.
- Mark quality: Good, Bad, Stale, Disconnected.
- Lock writes when PLC is disconnected.

## Output required

- Files changed.
- Polling behavior.
- Threading/async strategy.
- Failure handling.
