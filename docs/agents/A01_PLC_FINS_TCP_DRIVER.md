# Agent A01 - PLC FINS/TCP Driver

## Mission

Implement Omron CJ2M FINS/TCP communication for MVP.

## Must follow

- Read and follow `docs/SCADA_CJ2M_PLAN_V1.md`.
- Work mainly inside `src/ScadaCJ2M.Plc`.
- Use contracts from `src/ScadaCJ2M.Core/Plc`.
- Do not change `IPlcDriver` without explicit approval.
- Prioritize FINS/TCP before RS485.

## Scope

- TCP connect/disconnect.
- FINS/TCP handshake if required.
- Read word.
- Write word.
- Read bit.
- Write bit.
- Memory areas: CIO, W, H, D.
- PLC default IP: 192.168.250.1, port 9600.
- Timeout, error message, clean disconnect.

## Output required

- Files changed.
- Supported commands.
- Example read/write address.
- Test result.
- Known limitations.
