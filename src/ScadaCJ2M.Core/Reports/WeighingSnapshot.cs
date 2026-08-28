namespace ScadaCJ2M.Core.Reports;

public sealed record WeighingSnapshot(
    int ScaleNo,
    int ShiftNo,
    DateTimeOffset SnapshotTime,
    decimal InstantWeight,
    decimal TotalWeight,
    decimal ShiftWeight,
    decimal DayWeight,
    string SourceQuality);
