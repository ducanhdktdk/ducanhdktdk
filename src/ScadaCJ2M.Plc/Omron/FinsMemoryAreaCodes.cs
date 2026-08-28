using ScadaCJ2M.Core.Plc;

namespace ScadaCJ2M.Plc.Omron;

internal static class FinsMemoryAreaCodes
{
    public static byte GetCode(MemoryArea area, bool bitAccess)
    {
        return area switch
        {
            MemoryArea.Cio => bitAccess ? (byte)0x30 : (byte)0xB0,
            MemoryArea.Work => bitAccess ? (byte)0x31 : (byte)0xB1,
            MemoryArea.Holding => bitAccess ? (byte)0x32 : (byte)0xB2,
            MemoryArea.DataMemory => bitAccess ? (byte)0x02 : (byte)0x82,
            _ => throw new NotSupportedException($"Unsupported memory area: {area}.")
        };
    }
}
