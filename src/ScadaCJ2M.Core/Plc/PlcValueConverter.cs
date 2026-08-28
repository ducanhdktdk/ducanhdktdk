using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace ScadaCJ2M.Core.Plc;

public static class PlcValueConverter
{
    public static object Decode(ReadOnlySpan<ushort> words, PlcDataType dataType, PlcAddress? address = null)
    {
        EnsureSupportedDataType(dataType);

        return dataType switch
        {
            PlcDataType.Bit => DecodeBit(words, address),
            PlcDataType.Word => RequireWord(words),
            PlcDataType.Int => unchecked((short)RequireWord(words)),
            PlcDataType.UInt => RequireWord(words),
            PlcDataType.DInt => DecodeDInt(words),
            PlcDataType.Real => DecodeReal(words),
            PlcDataType.Bcd => DecodeBcdWord(RequireWord(words)),
            PlcDataType.String => DecodeString(words),
            _ => throw new ArgumentOutOfRangeException(nameof(dataType), dataType, "Unsupported PLC data type.")
        };
    }

    public static ushort[] Encode(object value, PlcDataType dataType, int wordLength = 0)
    {
        EnsureSupportedDataType(dataType);

        return dataType switch
        {
            PlcDataType.Bit => [Convert.ToBoolean(value, CultureInfo.InvariantCulture) ? (ushort)1 : (ushort)0],
            PlcDataType.Word => [Convert.ToUInt16(value, CultureInfo.InvariantCulture)],
            PlcDataType.Int => [unchecked((ushort)Convert.ToInt16(value, CultureInfo.InvariantCulture))],
            PlcDataType.UInt => [Convert.ToUInt16(value, CultureInfo.InvariantCulture)],
            PlcDataType.DInt => EncodeDInt(Convert.ToInt32(value, CultureInfo.InvariantCulture)),
            PlcDataType.Real => EncodeReal(Convert.ToSingle(value, CultureInfo.InvariantCulture)),
            PlcDataType.Bcd => [EncodeBcdWord(Convert.ToInt32(value, CultureInfo.InvariantCulture))],
            PlcDataType.String => EncodeString(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty, wordLength),
            _ => throw new ArgumentOutOfRangeException(nameof(dataType), dataType, "Unsupported PLC data type.")
        };
    }

    public static bool GetBit(ushort word, int bitIndex)
    {
        ValidateBitIndex(bitIndex);
        return (word & (1 << bitIndex)) != 0;
    }

    public static ushort SetBit(ushort word, int bitIndex, bool value)
    {
        ValidateBitIndex(bitIndex);
        return value
            ? (ushort)(word | (1 << bitIndex))
            : (ushort)(word & ~(1 << bitIndex));
    }

    public static int DecodeBcdWord(ushort word)
    {
        var result = 0;
        var multiplier = 1;

        for (var nibbleIndex = 0; nibbleIndex < 4; nibbleIndex++)
        {
            var digit = (word >> (nibbleIndex * 4)) & 0xF;
            if (digit > 9)
            {
                throw new FormatException($"Word 0x{word:X4} is not valid packed BCD.");
            }

            result += digit * multiplier;
            multiplier *= 10;
        }

        return result;
    }

    public static ushort EncodeBcdWord(int value)
    {
        if (value is < 0 or > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "BCD word value must be between 0 and 9999.");
        }

        var remaining = value;
        var word = 0;

        for (var nibbleIndex = 0; nibbleIndex < 4; nibbleIndex++)
        {
            var digit = remaining % 10;
            word |= digit << (nibbleIndex * 4);
            remaining /= 10;
        }

        return (ushort)word;
    }

    private static bool DecodeBit(ReadOnlySpan<ushort> words, PlcAddress? address)
    {
        var word = RequireWord(words);
        return address?.BitIndex is int bitIndex ? GetBit(word, bitIndex) : word != 0;
    }

    private static int DecodeDInt(ReadOnlySpan<ushort> words)
    {
        RequireWordCount(words, 2, PlcDataType.DInt);
        var raw = ((uint)words[0] << 16) | words[1];
        return unchecked((int)raw);
    }

    private static float DecodeReal(ReadOnlySpan<ushort> words)
    {
        RequireWordCount(words, 2, PlcDataType.Real);
        Span<byte> bytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt16BigEndian(bytes[..2], words[0]);
        BinaryPrimitives.WriteUInt16BigEndian(bytes[2..], words[1]);
        return BinaryPrimitives.ReadSingleBigEndian(bytes);
    }

    private static string DecodeString(ReadOnlySpan<ushort> words)
    {
        if (words.Length == 0)
        {
            return string.Empty;
        }

        var bytes = new byte[words.Length * 2];
        for (var i = 0; i < words.Length; i++)
        {
            bytes[i * 2] = (byte)(words[i] >> 8);
            bytes[(i * 2) + 1] = (byte)(words[i] & 0xFF);
        }

        return Encoding.ASCII.GetString(bytes).TrimEnd('\0');
    }

    private static ushort[] EncodeDInt(int value)
    {
        var raw = unchecked((uint)value);
        return [(ushort)(raw >> 16), (ushort)(raw & 0xFFFF)];
    }

    private static ushort[] EncodeReal(float value)
    {
        Span<byte> bytes = stackalloc byte[4];
        BinaryPrimitives.WriteSingleBigEndian(bytes, value);
        return
        [
            BinaryPrimitives.ReadUInt16BigEndian(bytes[..2]),
            BinaryPrimitives.ReadUInt16BigEndian(bytes[2..])
        ];
    }

    private static ushort[] EncodeString(string value, int wordLength)
    {
        if (wordLength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(wordLength), wordLength, "String word length cannot be negative.");
        }

        var bytes = Encoding.ASCII.GetBytes(value);
        var requiredWords = (bytes.Length + 1) / 2;
        var targetWords = wordLength == 0 ? requiredWords : wordLength;

        if (bytes.Length > targetWords * 2)
        {
            throw new ArgumentException($"String requires {requiredWords} PLC words but target length is {targetWords}.", nameof(value));
        }

        var result = new ushort[targetWords];
        for (var i = 0; i < bytes.Length; i++)
        {
            if (i % 2 == 0)
            {
                result[i / 2] |= (ushort)(bytes[i] << 8);
            }
            else
            {
                result[i / 2] |= bytes[i];
            }
        }

        return result;
    }

    private static ushort RequireWord(ReadOnlySpan<ushort> words)
    {
        RequireWordCount(words, 1, null);
        return words[0];
    }

    private static void RequireWordCount(ReadOnlySpan<ushort> words, int minimumWordCount, PlcDataType? dataType)
    {
        if (words.Length < minimumWordCount)
        {
            var target = dataType is null ? "value" : dataType.ToString();
            throw new ArgumentException($"{target} requires at least {minimumWordCount} PLC word(s), but received {words.Length}.", nameof(words));
        }
    }

    private static void EnsureSupportedDataType(PlcDataType dataType)
    {
        if (!Enum.IsDefined(dataType))
        {
            throw new ArgumentOutOfRangeException(nameof(dataType), dataType, "Unsupported PLC data type.");
        }
    }

    private static void ValidateBitIndex(int bitIndex)
    {
        if (bitIndex is < 0 or > 15)
        {
            throw new ArgumentOutOfRangeException(nameof(bitIndex), bitIndex, "Bit index must be between 0 and 15.");
        }
    }
}
