# Agent A07 - Weighing Snapshot and Excel Report

## Mission

Implement weighing snapshot and Excel report workflow.

## Must follow

- System has 2 belt scales.
- One day has 3 shifts.
- Shift and snapshot time are configurable.
- Report output is Excel only in MVP.

## Scope

- Snapshot instant weight, total weight, shift weight, day weight.
- Save snapshot to PostgreSQL through infrastructure service.
- Export monthly Excel template `report_thang_nam.xlsx`.
- Print directly from app if available.

## Output required

- Files changed.
- Snapshot schedule behavior.
- Excel template assumptions.
- Print limitation if any.
