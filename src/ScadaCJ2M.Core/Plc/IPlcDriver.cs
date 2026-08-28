namespace ScadaCJ2M.Core.Plc;

public interface IPlcDriver : IAsyncDisposable
{
    string Name { get; }

    bool IsConnected { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);

    Task DisconnectAsync(CancellationToken cancellationToken = default);

    Task<PlcReadResult> ReadAsync(
        PlcAddress address,
        PlcDataType dataType,
        CancellationToken cancellationToken = default);

    Task<PlcWriteResult> WriteAsync(
        PlcAddress address,
        PlcDataType dataType,
        object value,
        CancellationToken cancellationToken = default);
}
