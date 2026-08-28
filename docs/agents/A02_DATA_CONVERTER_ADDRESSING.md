# Agent A02 - Data Converter and Addressing

## Mission

Implement address parsing and data conversion for PLC values.

## Must follow

- Read and follow `docs/SCADA_CJ2M_PLAN_V1.md`.
- Work mainly inside `src/ScadaCJ2M.Core/Plc` and `src/ScadaCJ2M.Plc`.
- Do not change project architecture without approval.

## Scope

- Parse address formats such as `CIO100.00`, `W10.01`, `H20.00`, `D100`.
- Convert Bit, Word, Int, UInt, DInt, Real IEEE754 32-bit, BCD, String.
- REAL word order is normal.
- Validate invalid bit index, negative address, unsupported data type.

## Output required

- Files changed.
- Conversion rules.
- Test cases.
- Edge cases not covered.
