using System.Buffers.Binary;
using ScadaCJ2M.Core.Plc;

namespace ScadaCJ2M.Plc.Omron;

internal static class FinsMemoryCommandBuilder
{
    public const byte MemoryAreaReadMainCode = 0x01;
    public const byte MemoryAreaReadSubCode = 0x01;
    public const byte MemoryAreaWriteMainCode = 0x01;
    public const byte MemoryAreaWriteSubCode = 0x02;

    public static byte[] BuildReadCommand(
        FinsTcpOptions options,
        byte serviceId,
        PlcAddress address,
        int count,
        bool bitAccess)
    {
        var command = new byte[18];
        WriteFinsHeader(command, options, serviceId);
        command[10] = MemoryAreaReadMainCode;
        command[11] = MemoryAreaReadSubCode;
        WriteMemoryAddress(command.AsSpan(12), address, bitAccess);
        BinaryPrimitives.WriteUInt16BigEndian(command.AsSpan(16), checked((ushort)count));
        return command;
    }

    public static byte[] BuildWriteCommand(
        FinsTcpOptions options,
        byte serviceId,
        PlcAddress address,
        int count,
        bool bitAccess,
        byte[] payload)
    {
        var command = new byte[18 + payload.Length];
        WriteFinsHeader(command, options, serviceId);
        command[10] = MemoryAreaWriteMainCode;
        command[11] = MemoryAreaWriteSubCode;
        WriteMemoryAddress(command.AsSpan(12), address, bitAccess);
        BinaryPrimitives.WriteUInt16BigEndian(command.AsSpan(16), checked((ushort)count));
        payload.CopyTo(command.AsSpan(18));
        return command;
    }

    private static void WriteFinsHeader(Span<byte> buffer, FinsTcpOptions options, byte serviceId)
    {
        buffer[0] = 0x80;
        buffer[1] = 0x00;
        buffer[2] = options.GatewayCount;
        buffer[3] = options.DestinationNetwork;
        buffer[4] = options.DestinationNode;
        buffer[5] = options.DestinationUnit;
        buffer[6] = options.SourceNetwork;
        buffer[7] = options.SourceNode;
        buffer[8] = options.SourceUnit;
        buffer[9] = serviceId;
    }

    private static void WriteMemoryAddress(Span<byte> buffer, PlcAddress address, bool bitAccess)
    {
        buffer[0] = FinsMemoryAreaCodes.GetCode(address.Area, bitAccess);
        BinaryPrimitives.WriteUInt16BigEndian(buffer[1..3], checked((ushort)address.WordAddress));
        buffer[3] = bitAccess ? checked((byte)address.BitIndex!.Value) : (byte)0;
    }
}
