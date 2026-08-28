namespace ScadaCJ2M.Core.Plc;

public sealed record PlcReadResult(
    bool IsSuccess,
    object? Value,
    PlcAddress Address,
    PlcDataType DataType,
    DateTimeOffset Timestamp,
    string? ErrorMessage = null)
{
    public static PlcReadResult Success(PlcAddress address, PlcDataType dataType, object value)
    {
        return new PlcReadResult(true, value, address, dataType, DateTimeOffset.Now);
    }

    public static PlcReadResult Failure(PlcAddress address, PlcDataType dataType, string errorMessage)
    {
        return new PlcReadResult(false, null, address, dataType, DateTimeOffset.Now, errorMessage);
    }
}
