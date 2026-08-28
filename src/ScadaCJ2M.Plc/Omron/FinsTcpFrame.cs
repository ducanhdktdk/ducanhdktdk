namespace ScadaCJ2M.Plc.Omron;

internal sealed record FinsTcpFrame(int Command, int ErrorCode, byte[] Payload);
