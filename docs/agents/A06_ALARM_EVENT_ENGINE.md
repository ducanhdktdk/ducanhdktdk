# Agent A06 - Alarm and Event Engine

## Mission

Implement alarm and event handling for SCADA MVP.

## Must follow

- Alarm bit ON means fault.
- No delay, no hysteresis, no mandatory ACK in MVP.
- Keep alarm history even if alarm clears before operator action.

## Scope

- Motor fault.
- Emergency pull cord.
- Scale overload.
- PLC disconnected.
- DB disconnected.
- Analog HiHi.
- Event types listed in the plan.

## Output required

- Files changed.
- Alarm state rules.
- Event types implemented.
- Known limitations.
