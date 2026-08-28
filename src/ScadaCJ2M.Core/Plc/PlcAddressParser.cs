using System.Globalization;

namespace ScadaCJ2M.Core.Plc;

public static class PlcAddressParser
{
    public static PlcAddress Parse(string input)
    {
        if (TryParse(input, out var address, out var errorMessage))
        {
            return address;
        }

        throw new FormatException(errorMessage);
    }

    public static bool TryParse(string? input, out PlcAddress address, out string errorMessage)
    {
        address = default!;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            errorMessage = "PLC address is required.";
            return false;
        }

        var text = input.Trim().Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        var areaLength = GetAreaPrefixLength(text);
        if (areaLength == 0)
        {
            errorMessage = $"Unsupported PLC memory area in address '{input}'. Supported areas are CIO, W, H and D.";
            return false;
        }

        var areaText = text[..areaLength];
        var remaining = text[areaLength..];
        if (remaining.Length == 0)
        {
            errorMessage = $"Missing word address in PLC address '{input}'.";
            return false;
        }

        var dotIndex = remaining.IndexOf('.', StringComparison.Ordinal);
        var wordText = dotIndex < 0 ? remaining : remaining[..dotIndex];
        var bitText = dotIndex < 0 ? null : remaining[(dotIndex + 1)..];

        if (!int.TryParse(wordText, NumberStyles.None, CultureInfo.InvariantCulture, out var wordAddress))
        {
            errorMessage = $"Invalid word address '{wordText}' in PLC address '{input}'.";
            return false;
        }

        if (wordAddress < 0)
        {
            errorMessage = $"Word address cannot be negative in PLC address '{input}'.";
            return false;
        }

        int? bitIndex = null;
        if (bitText is not null)
        {
            if (bitText.Length == 0)
            {
                errorMessage = $"Missing bit index in PLC address '{input}'.";
                return false;
            }

            if (!int.TryParse(bitText, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedBitIndex))
            {
                errorMessage = $"Invalid bit index '{bitText}' in PLC address '{input}'.";
                return false;
            }

            if (parsedBitIndex is < 0 or > 15)
            {
                errorMessage = $"Bit index must be between 0 and 15 in PLC address '{input}'.";
                return false;
            }

            bitIndex = parsedBitIndex;
        }

        address = new PlcAddress(ParseArea(areaText), wordAddress, bitIndex);
        return true;
    }

    public static bool IsValidForDataType(PlcAddress address, PlcDataType dataType, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (!Enum.IsDefined(dataType))
        {
            errorMessage = $"Unsupported PLC data type '{dataType}'.";
            return false;
        }

        if (address.WordAddress < 0)
        {
            errorMessage = "Word address cannot be negative.";
            return false;
        }

        if (address.Length <= 0)
        {
            errorMessage = "Address length must be greater than zero.";
            return false;
        }

        if (address.BitIndex is < 0 or > 15)
        {
            errorMessage = "Bit index must be between 0 and 15.";
            return false;
        }

        if (dataType == PlcDataType.Bit)
        {
            if (address.BitIndex is null)
            {
                errorMessage = $"Address '{address}' must include a bit index when data type is '{dataType}'.";
                return false;
            }

            return true;
        }

        if (address.BitIndex is not null)
        {
            errorMessage = $"Address '{address}' contains a bit index but data type is '{dataType}'.";
            return false;
        }

        return true;
    }

    private static int GetAreaPrefixLength(string text)
    {
        if (text.StartsWith("CIO", StringComparison.Ordinal))
        {
            return 3;
        }

        if (text.StartsWith("W", StringComparison.Ordinal) ||
            text.StartsWith("H", StringComparison.Ordinal) ||
            text.StartsWith("D", StringComparison.Ordinal))
        {
            return 1;
        }

        return 0;
    }

    private static MemoryArea ParseArea(string area)
    {
        return area switch
        {
            "CIO" => MemoryArea.Cio,
            "W" => MemoryArea.Work,
            "H" => MemoryArea.Holding,
            "D" => MemoryArea.DataMemory,
            _ => throw new ArgumentOutOfRangeException(nameof(area), area, "Unsupported PLC memory area.")
        };
    }
}
