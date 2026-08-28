# Agent A10 - Backup, Archive, 24/7 Hardening

## Mission

Improve long-term reliability for 24/7 operation.

## Must follow

- Any change to backup/archive policy must be proposed before implementation.
- System must keep PLC operation independent from DB status.

## Scope

- PostgreSQL backup to external drive.
- Disk space warning.
- Archive old data to external file.
- Reconnect PLC.
- Buffer when DB disconnected.
- Long-run test checklist.

## Output required

- Files changed.
- Backup/archive behavior.
- Failure recovery behavior.
- Remaining operational risks.
