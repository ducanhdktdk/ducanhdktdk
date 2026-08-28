namespace ScadaCJ2M.Core.Events;

public sealed record EventLogEntry(
    DateTimeOffset Timestamp,
    string EventType,
    string Message,
    string? UserName = null,
    string? DeviceName = null,
    string? TagName = null,
    bool IsSuccess = true);
