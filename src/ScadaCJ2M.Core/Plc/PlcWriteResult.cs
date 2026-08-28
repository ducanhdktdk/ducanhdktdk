namespace ScadaCJ2M.Core.Plc;

public sealed record PlcWriteResult(
    bool IsSuccess,
    PlcAddress Address,
    PlcDataType DataType,
    object? WrittenValue,
    DateTimeOffset Timestamp,
    string? ErrorMessage = null)
{
    public static PlcWriteResult Success(PlcAddress address, PlcDataType dataType, object? writtenValue)
    {
        return new PlcWriteResult(true, address, dataType, writtenValue, DateTimeOffset.Now);
    }

    public static PlcWriteResult Failure(PlcAddress address, PlcDataType dataType, object? attemptedValue, string errorMessage)
    {
        return new PlcWriteResult(false, address, dataType, attemptedValue, DateTimeOffset.Now, errorMessage);
    }
}
