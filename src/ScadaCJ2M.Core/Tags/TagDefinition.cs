using ScadaCJ2M.Core.Plc;

namespace ScadaCJ2M.Core.Tags;

public sealed record TagDefinition
{
    public required string TagName { get; init; }

    public required string DisplayName { get; init; }

    public required PlcAddress Address { get; init; }

    public required PlcDataType DataType { get; init; }

    public PlcAccessMode AccessMode { get; init; } = PlcAccessMode.ReadOnly;

    public string? GroupName { get; init; }

    public string? DeviceName { get; init; }

    public string? Unit { get; init; }

    public decimal Scale { get; init; } = 1;

    public decimal Offset { get; init; }

    public bool IsActive { get; init; } = true;

    public bool IsLogged { get; init; }

    public string? Description { get; init; }
}
