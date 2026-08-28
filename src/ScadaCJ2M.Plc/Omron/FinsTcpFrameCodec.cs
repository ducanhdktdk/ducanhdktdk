using System.Buffers.Binary;

namespace ScadaCJ2M.Plc.Omron;

internal static class FinsTcpFrameCodec
{
    public const int HeaderLength = 16;
    public const int FinsCommandCode = 2;

    public static byte[] BuildHandshakeFrame(byte sourceNode)
    {
        var frame = new byte[20];
        WriteAsciiFins(frame);
        WriteInt32(frame.AsSpan(4), 12);
        WriteInt32(frame.AsSpan(8), 0);
        WriteInt32(frame.AsSpan(12), 0);
        WriteInt32(frame.AsSpan(16), sourceNode);
        return frame;
    }

    public static byte[] BuildCommandFrame(byte[] command)
    {
        var length = 8 + command.Length;
        var frame = new byte[HeaderLength + command.Length];
        WriteAsciiFins(frame);
        WriteInt32(frame.AsSpan(4), length);
        WriteInt32(frame.AsSpan(8), FinsCommandCode);
        WriteInt32(frame.AsSpan(12), 0);
        command.CopyTo(frame.AsSpan(HeaderLength));
        return frame;
    }

    public static FinsTcpFrame Decode(ReadOnlySpan<byte> header, byte[] payload)
    {
        if (header.Length != HeaderLength)
        {
            throw new OmronFinsException($"FINS/TCP header must be {HeaderLength} bytes.");
        }

        if (header[0] != 'F' || header[1] != 'I' || header[2] != 'N' || header[3] != 'S')
        {
            throw new OmronFinsException("Invalid FINS/TCP response header.");
        }

        var length = ReadInt32(header[4..]);
        var expectedPayloadLength = length - 8;
        if (length < 8 || expectedPayloadLength != payload.Length)
        {
            throw new OmronFinsException($"Invalid FINS/TCP response length: {length}.");
        }

        return new FinsTcpFrame(
            ReadInt32(header[8..]),
            ReadInt32(header[12..]),
            payload);
    }

    public static int GetPayloadLength(ReadOnlySpan<byte> header)
    {
        if (header.Length != HeaderLength)
        {
            throw new OmronFinsException($"FINS/TCP header must be {HeaderLength} bytes.");
        }

        if (header[0] != 'F' || header[1] != 'I' || header[2] != 'N' || header[3] != 'S')
        {
            throw new OmronFinsException("Invalid FINS/TCP response header.");
        }

        var length = ReadInt32(header[4..]);
        if (length < 8)
        {
            throw new OmronFinsException($"Invalid FINS/TCP response length: {length}.");
        }

        return length - 8;
    }

    private static void WriteAsciiFins(Span<byte> buffer)
    {
        buffer[0] = (byte)'F';
        buffer[1] = (byte)'I';
        buffer[2] = (byte)'N';
        buffer[3] = (byte)'S';
    }

    private static void WriteInt32(Span<byte> buffer, int value)
    {
        BinaryPrimitives.WriteInt32BigEndian(buffer, value);
    }

    private static int ReadInt32(ReadOnlySpan<byte> buffer)
    {
        return BinaryPrimitives.ReadInt32BigEndian(buffer);
    }
}
