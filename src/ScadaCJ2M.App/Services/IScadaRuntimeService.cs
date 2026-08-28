using ScadaCJ2M.Plc.Omron;

namespace ScadaCJ2M.App.Services;

public interface IScadaRuntimeService : IAsyncDisposable
{
    event EventHandler? StatusChanged;

    RuntimeMode Mode { get; }

    bool IsConnected { get; }

    string ConnectionStatus { get; }

    Task UseMockAsync();

    Task ConnectFinsAsync(FinsTcpOptions options, CancellationToken cancellationToken = default);

    Task DisconnectAsync(CancellationToken cancellationToken = default);

    Task<RuntimeReadResult> ReadAsync(string address, string dataType, CancellationToken cancellationToken = default);

    Task<RuntimeWriteResult> WriteAsync(string address, string dataType, string value, CancellationToken cancellationToken = default);

    Task<RuntimeWriteResult> ToggleBitAsync(string address, CancellationToken cancellationToken = default);
}
