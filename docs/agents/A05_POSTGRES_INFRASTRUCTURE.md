# Agent A05 - PostgreSQL Infrastructure

## Mission

Implement PostgreSQL schema and infrastructure layer.

## Must follow

- Read database plan in `docs/SCADA_CJ2M_PLAN_V1.md`.
- Work mainly inside `src/ScadaCJ2M.Infrastructure`.
- Schema changes that affect reports or long-term archive must be proposed before implementation.

## Scope

- Users and roles.
- Tags.
- Event logs.
- Alarm events.
- Weighing snapshots.
- DB connection status.
- Local buffer strategy when DB is disconnected.

## Output required

- SQL/schema files changed.
- Repository/service files changed.
- Migration or initialization approach.
- Backup/archive impact.
