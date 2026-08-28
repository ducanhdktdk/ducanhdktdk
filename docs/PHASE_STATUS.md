# Phase Status

## Phase 1 - Project foundation

Status: DONE

Completed:

- Created .NET solution structure.
- Created WPF MVVM shell.
- Added simple test UI pages for overview, memory testing, weighing, alarm, event history, report, login and FINS/TCP settings.
- Created Core, Plc, Infrastructure and Reporting projects.
- Created multi-agent workflow documents.

Verification:

- `dotnet build ScadaCJ2M.slnx --no-restore`: pass.

UI test scope:

- Overview page shows 5 conveyors.
- Conveyor run bits use `CIO0.00` to `CIO0.04`.
- Emergency/system bit uses `CIO0.05`.
- Conveyor fault examples use `CIO1.00` to `CIO1.04`.
- Memory test page includes CIO, W, H and D cells.
- FINS/TCP settings page includes PLC IP, port, PC source node, PLC destination node and timeout.
- Runtime service supports two UI modes:
  - Mock mode for testing without PLC.
  - FINS/TCP mode using the Omron CJ2M driver.
- Settings page can validate config, switch back to Mock, connect FINS/TCP and disconnect.
- Memory test page allows adding custom test cells for CIO, W, H and D addresses.

## Phase 2 - FINS/TCP driver MVP

Status: IN_PROGRESS

Completed:

- Added PLC address parser for CIO, W, H and D.
- Added PLC value converter for Bit, Word, Int, UInt, DInt, Real, BCD and String.
- Added Omron FINS/TCP driver structure.
- Added FINS/TCP handshake frame.
- Added FINS/TCP memory area read/write command builder.
- Added read/write path for word and bit data.
- Added read retry and reconnect.
- Added disconnected write lock for never-connected/disconnected state.
- Added FINS response validation for service id, command echo and end code.
- Added app runtime wrapper so the WPF UI can call the FINS/TCP driver from test pages.
- Added Core converter/address tests.
- Added PLC frame and fake TCP server runtime tests.

Verification:

- `dotnet build ScadaCJ2M.slnx --no-restore`: pass.
- `dotnet run --project tests\ScadaCJ2M.Core.Tests\ScadaCJ2M.Core.Tests.csproj --no-restore`: pass.
- `dotnet run --project tests\ScadaCJ2M.Plc.Tests\ScadaCJ2M.Plc.Tests.csproj --no-restore`: pass.

Not completed:

- Real PLC test against `192.168.250.1`.
- Confirm FINS source/destination node behavior on the actual CJ2M-CPU32.
- Confirm whether D-area bit access is allowed in this project.
- Confirm write retry policy for motor/control commands.
- Confirm final write-lock owner: driver only or Phase 3 Realtime Tag Engine connection quality.

## Owner decisions pending

1. Write retry policy:
   - Option A: retry read only; write does not retry automatically to avoid duplicate control commands.
   - Option B: retry write for all writes.
   - Option C: retry write only for idempotent writes such as set memory value, not momentary commands.

2. FINS node behavior:
   - Option A: use manual `SourceNode=10`, `DestinationNode=1`.
   - Option B: parse and use negotiated node values from PLC handshake.
   - Option C: support both by config, default negotiated.

3. D-area bit access:
   - Option A: allow `D100.00`.
   - Option B: block bit access for D area and use D only for word/int/real/string.

4. Write lock:
   - Option A: driver blocks only when disconnected; Phase 3 Realtime Tag Engine handles full connection quality lock.
   - Option B: driver owns stricter connection health and blocks writes after failed heartbeat.

5. Strict FINS validation:
   - Option A: validate exact data length and node header.
   - Option B: keep current validation: service id, command echo, end code and max payload.
