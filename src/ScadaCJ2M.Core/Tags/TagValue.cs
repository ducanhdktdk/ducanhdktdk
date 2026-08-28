namespace ScadaCJ2M.Core.Tags;

public sealed record TagValue(
    TagDefinition Tag,
    object? Value,
    TagQuality Quality,
    DateTimeOffset Timestamp,
    string? Message = null);
