using ScadaCJ2M.Core.Plc;
using ScadaCJ2M.Plc.Omron;

namespace ScadaCJ2M.App.Services;

public sealed class ScadaRuntimeService : IScadaRuntimeService
{
    private readonly TestRuntimeService _mock = new();
    private OmronFinsTcpDriver? _finsDriver;
    private RuntimeMode _mode = RuntimeMode.Mock;
    private string _connectionStatus = "PLC: Mock";

    public event EventHandler? StatusChanged;

    public RuntimeMode Mode => _mode;

    public bool IsConnected => _mode == RuntimeMode.Mock || _finsDriver?.IsConnected == true;

    public string ConnectionStatus => _connectionStatus;

    public async Task UseMockAsync()
    {
        await DisconnectFinsCoreAsync();
        _mode = RuntimeMode.Mock;
        _connectionStatus = "PLC: Mock";
        RaiseStatusChanged();
    }

    public async Task ConnectFinsAsync(FinsTcpOptions options, CancellationToken cancellationToken = default)
    {
        await DisconnectFinsCoreAsync();

        _mode = RuntimeMode.FinsTcp;
        _connectionStatus = $"PLC: Connecting {options.Host}:{options.Port}";
        RaiseStatusChanged();

        _finsDriver = new OmronFinsTcpDriver(options);
        try
        {
            await _finsDriver.ConnectAsync(cancellationToken);
            _connectionStatus = $"PLC: FINS/TCP connected {options.Host}:{options.Port}";
            RaiseStatusChanged();
        }
        catch
        {
            await DisconnectFinsCoreAsync();
            _connectionStatus = $"PLC: FINS/TCP connect failed {options.Host}:{options.Port}";
            RaiseStatusChanged();
            throw;
        }
    }

    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        await DisconnectFinsCoreAsync();
        _connectionStatus = _mode == RuntimeMode.Mock ? "PLC: Mock" : "PLC: Disconnected";
        RaiseStatusChanged();
    }

    public async Task<RuntimeReadResult> ReadAsync(string address, string dataType, CancellationToken cancellationToken = default)
    {
        if (!TryParseRequest(address, dataType, out var plcAddress, out var plcDataType, out var error))
        {
            return RuntimeReadResult.Failure(error);
        }

        if (_mode == RuntimeMode.Mock)
        {
            return RuntimeReadResult.Success(_mock.Read(plcAddress.ToString()), $"Mock read {plcAddress}");
        }

        if (_finsDriver is null || !_finsDriver.IsConnected)
        {
            _connectionStatus = "PLC: Disconnected";
            RaiseStatusChanged();
            return RuntimeReadResult.Failure("PLC is not connected.");
        }

        var result = await _finsDriver.ReadAsync(plcAddress, plcDataType, cancellationToken);
        if (!result.IsSuccess)
        {
            _connectionStatus = "PLC: Read failed";
            RaiseStatusChanged();
            return RuntimeReadResult.Failure(result.ErrorMessage ?? "Read failed.");
        }

        _connectionStatus = "PLC: FINS/TCP connected";
        RaiseStatusChanged();
        return RuntimeReadResult.Success(result.Value, $"FINS read {plcAddress}");
    }

    public async Task<RuntimeWriteResult> WriteAsync(string address, string dataType, string value, CancellationToken cancellationToken = default)
    {
        if (!TryParseRequest(address, dataType, out var plcAddress, out var plcDataType, out var error))
        {
            return RuntimeWriteResult.Failure(error);
        }

        if (!TryConvertWriteValue(value, plcDataType, out var convertedValue, out error))
        {
            return RuntimeWriteResult.Failure(error);
        }

        if (_mode == RuntimeMode.Mock)
        {
            _mock.Write(plcAddress.ToString(), convertedValue!);
            return RuntimeWriteResult.Success($"Mock wrote {plcAddress}");
        }

        if (_finsDriver is null || !_finsDriver.IsConnected)
        {
            _connectionStatus = "PLC: Disconnected";
            RaiseStatusChanged();
            return RuntimeWriteResult.Failure("PLC write is locked because PLC is disconnected.");
        }

        var result = await _finsDriver.WriteAsync(plcAddress, plcDataType, convertedValue!, cancellationToken);
        if (!result.IsSuccess)
        {
            _connectionStatus = "PLC: Write failed";
            RaiseStatusChanged();
            return RuntimeWriteResult.Failure(result.ErrorMessage ?? "Write failed.");
        }

        _connectionStatus = "PLC: FINS/TCP connected";
        RaiseStatusChanged();
        return RuntimeWriteResult.Success($"FINS wrote {plcAddress}");
    }

    public async Task<RuntimeWriteResult> ToggleBitAsync(string address, CancellationToken cancellationToken = default)
    {
        var read = await ReadAsync(address, PlcDataType.Bit.ToString(), cancellationToken);
        if (!read.IsSuccess)
        {
            return RuntimeWriteResult.Failure(read.Message);
        }

        var nextValue = !(read.Value.Equals("true", StringComparison.OrdinalIgnoreCase) || read.Value == "1");
        return await WriteAsync(address, PlcDataType.Bit.ToString(), nextValue ? "1" : "0", cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await DisconnectFinsCoreAsync();
    }

    private async Task DisconnectFinsCoreAsync()
    {
        if (_finsDriver is not null)
        {
            await _finsDriver.DisposeAsync();
            _finsDriver = null;
        }
    }

    private static bool TryParseRequest(
        string address,
        string dataType,
        out PlcAddress plcAddress,
        out PlcDataType plcDataType,
        out string error)
    {
        plcAddress = default!;
        plcDataType = default;
        error = string.Empty;

        if (!PlcAddressParser.TryParse(address, out plcAddress, out error))
        {
            return false;
        }

        if (!Enum.TryParse(dataType, ignoreCase: true, out plcDataType))
        {
            error = $"Unsupported data type '{dataType}'.";
            return false;
        }

        if (!PlcAddressParser.IsValidForDataType(plcAddress, plcDataType, out error))
        {
            return false;
        }

        return true;
    }

    private static bool TryConvertWriteValue(string value, PlcDataType dataType, out object? convertedValue, out string error)
    {
        convertedValue = null;
        error = string.Empty;

        try
        {
            convertedValue = dataType switch
            {
                PlcDataType.Bit => value is "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase) || value.Equals("on", StringComparison.OrdinalIgnoreCase),
                PlcDataType.Word => ushort.Parse(value, System.Globalization.CultureInfo.InvariantCulture),
                PlcDataType.Int => short.Parse(value, System.Globalization.CultureInfo.InvariantCulture),
                PlcDataType.UInt => ushort.Parse(value, System.Globalization.CultureInfo.InvariantCulture),
                PlcDataType.DInt => int.Parse(value, System.Globalization.CultureInfo.InvariantCulture),
                PlcDataType.Real => float.Parse(value, System.Globalization.CultureInfo.InvariantCulture),
                PlcDataType.Bcd => int.Parse(value, System.Globalization.CultureInfo.InvariantCulture),
                PlcDataType.String => value,
                _ => throw new NotSupportedException($"Unsupported data type '{dataType}'.")
            };
            return true;
        }
        catch (Exception ex)
        {
            error = $"Invalid value for {dataType}: {ex.Message}";
            return false;
        }
    }

    private void RaiseStatusChanged()
    {
        StatusChanged?.Invoke(this, EventArgs.Empty);
    }
}
