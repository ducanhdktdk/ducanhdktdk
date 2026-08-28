# Agent A09 - RS485 Host Link and Modbus RTU

## Mission

Implement RS485 communication after FINS/TCP MVP is stable.

## Must follow

- Do not start before FINS/TCP core is working unless explicitly requested.
- Host Link is priority for Omron memory access.
- Modbus RTU requires confirmed PLC register mapping.

## Scope

- Configurable baudrate, parity, data bits, stop bits, station/slave id.
- Host Link read/write memory.
- Modbus RTU read/write registers after mapping is confirmed.

## Output required

- Files changed.
- Serial settings supported.
- Protocol limitations.
- Test procedure.
