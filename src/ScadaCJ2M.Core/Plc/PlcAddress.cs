namespace ScadaCJ2M.Core.Plc;

public sealed record PlcAddress(
    MemoryArea Area,
    int WordAddress,
    int? BitIndex = null,
    int Length = 1)
{
    public override string ToString()
    {
        var area = Area switch
        {
            MemoryArea.Cio => "CIO",
            MemoryArea.Work => "W",
            MemoryArea.Holding => "H",
            MemoryArea.DataMemory => "D",
            _ => Area.ToString()
        };

        return BitIndex is null
            ? $"{area}{WordAddress}"
            : $"{area}{WordAddress}.{BitIndex:00}";
    }
}
