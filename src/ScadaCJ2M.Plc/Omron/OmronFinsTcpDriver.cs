using System.Buffers.Binary;
using System.Net.Sockets;
using ScadaCJ2M.Core.Plc;

namespace ScadaCJ2M.Plc.Omron;

public sealed class OmronFinsTcpDriver : IPlcDriver
{
    private readonly FinsTcpOptions _options;
    private readonly SemaphoreSlim _syncLock = new(1, 1);
    private TcpClient? _client;
    private NetworkStream? _stream;
    private byte _serviceId;

    public OmronFinsTcpDriver(FinsTcpOptions options)
    {
        _options = options;
    }

    public string Name => "Omron FINS/TCP";

    public bool IsConnected => _client?.Connected == true && _stream is not null;

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        if (IsConnected)
        {
            return;
        }

        await _syncLock.WaitAsync(cancellationToken);
        try
        {
            if (IsConnected)
            {
                return;
            }

            await DisconnectCoreAsync();

            _client = new TcpClient
            {
                ReceiveTimeout = _options.TimeoutMilliseconds,
                SendTimeout = _options.TimeoutMilliseconds
            };

            await _client.ConnectAsync(_options.Host, _options.Port, cancellationToken);
            _stream = _client.GetStream();

            await SendHandshakeAsync(cancellationToken);
        }
        catch
        {
            await DisconnectCoreAsync();
            throw;
        }
        finally
        {
            _syncLock.Release();
        }
    }

    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        await _syncLock.WaitAsync(cancellationToken);
        try
        {
            await DisconnectCoreAsync();
        }
        finally
        {
            _syncLock.Release();
        }
    }

    public async Task<PlcReadResult> ReadAsync(
        PlcAddress address,
        PlcDataType dataType,
        CancellationToken cancellationToken = default)
    {
        if (!TryValidateAddress(address, dataType, out var errorMessage))
        {
            return PlcReadResult.Failure(address, dataType, errorMessage);
        }

        return await ExecuteWithRetryAsync(
            () => ReadOnceAsync(address, dataType, cancellationToken),
            ex => PlcReadResult.Failure(address, dataType, ex.Message),
            _options.ReadRetryCount,
            cancellationToken);
    }

    public async Task<PlcWriteResult> WriteAsync(
        PlcAddress address,
        PlcDataType dataType,
        object value,
        CancellationToken cancellationToken = default)
    {
        if (!TryValidateAddress(address, dataType, out var errorMessage))
        {
            return PlcWriteResult.Failure(address, dataType, value, errorMessage);
        }

        if (_options.BlockWritesWhenDisconnected && !IsConnected)
        {
            return PlcWriteResult.Failure(address, dataType, value, "PLC write is locked because PLC is disconnected.");
        }

        if (_options.RetryWrites)
        {
            return await ExecuteWithRetryAsync(
                () => WriteOnceAsync(address, dataType, value, cancellationToken),
                ex => PlcWriteResult.Failure(address, dataType, value, ex.Message),
                _options.ReadRetryCount,
                cancellationToken);
        }

        try
        {
            return await WriteOnceAsync(address, dataType, value, cancellationToken);
        }
        catch (Exception ex)
        {
            await DisconnectCoreAsync();
            return PlcWriteResult.Failure(address, dataType, value, ex.Message);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await DisconnectCoreAsync();
        _syncLock.Dispose();
    }

    private async Task<PlcReadResult> ReadOnceAsync(
        PlcAddress address,
        PlcDataType dataType,
        CancellationToken cancellationToken)
    {
        await EnsureConnectedAsync(cancellationToken);

        var serviceId = NextServiceId();
        var wordCount = GetWordCount(address, dataType);
        var bitAccess = dataType == PlcDataType.Bit;
        var command = FinsMemoryCommandBuilder.BuildReadCommand(_options, serviceId, address, wordCount, bitAccess);
        var response = await ExecuteFinsCommandAsync(
            command,
            serviceId,
            FinsMemoryCommandBuilder.MemoryAreaReadMainCode,
            FinsMemoryCommandBuilder.MemoryAreaReadSubCode,
            cancellationToken);

        var expectedByteCount = bitAccess ? 1 : wordCount * 2;
        if (response.Length < expectedByteCount)
        {
            return PlcReadResult.Failure(address, dataType, $"PLC response is too short. Expected {expectedByteCount} bytes, got {response.Length}.");
        }

        var value = bitAccess
            ? response[0] != 0
            : PlcValueConverter.Decode(BytesToWords(response, wordCount), dataType, address);

        return PlcReadResult.Success(address, dataType, value);
    }

    private async Task<PlcWriteResult> WriteOnceAsync(
        PlcAddress address,
        PlcDataType dataType,
        object value,
        CancellationToken cancellationToken)
    {
        await EnsureConnectedAsync(cancellationToken);

        var serviceId = NextServiceId();
        var wordCount = GetWordCount(address, dataType);
        var bitAccess = dataType == PlcDataType.Bit;
        var payload = bitAccess
            ? [(byte)(Convert.ToBoolean(value) ? 1 : 0)]
            : WordsToBytes(PlcValueConverter.Encode(value, dataType, wordCount));
        var command = FinsMemoryCommandBuilder.BuildWriteCommand(_options, serviceId, address, wordCount, bitAccess, payload);

        await ExecuteFinsCommandAsync(
            command,
            serviceId,
            FinsMemoryCommandBuilder.MemoryAreaWriteMainCode,
            FinsMemoryCommandBuilder.MemoryAreaWriteSubCode,
            cancellationToken);

        return PlcWriteResult.Success(address, dataType, value);
    }

    private async Task<T> ExecuteWithRetryAsync<T>(
        Func<Task<T>> operation,
        Func<Exception, T> createFailure,
        int retryCount,
        CancellationToken cancellationToken)
    {
        Exception? lastException = null;
        var attempts = Math.Max(1, retryCount + 1);

        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex) when (IsTransient(ex) && attempt < attempts)
            {
                lastException = ex;
                await DisconnectCoreAsync();
                await Task.Delay(_options.RetryDelayMilliseconds, cancellationToken);
            }
            catch (Exception ex)
            {
                lastException = ex;
                break;
            }
        }

        await DisconnectCoreAsync();
        return createFailure(lastException ?? new OmronFinsException("PLC operation failed."));
    }

    private static bool IsTransient(Exception ex)
    {
        return ex is IOException or SocketException or TimeoutException or OperationCanceledException;
    }

    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        if (!IsConnected)
        {
            await ConnectAsync(cancellationToken);
        }
    }

    private async Task SendHandshakeAsync(CancellationToken cancellationToken)
    {
        var frame = FinsTcpFrameCodec.BuildHandshakeFrame(_options.SourceNode);
        await WriteBytesAsync(frame, cancellationToken);
        var response = await ReadFinsTcpFrameAsync(cancellationToken);

        if (response.Command != 1)
        {
            throw new OmronFinsException($"Unexpected FINS/TCP handshake response command: {response.Command}.");
        }

        if (response.ErrorCode != 0)
        {
            throw new OmronFinsException($"FINS/TCP handshake failed. Error code: 0x{response.ErrorCode:X8}.");
        }
    }

    private async Task<byte[]> ExecuteFinsCommandAsync(
        byte[] command,
        byte expectedServiceId,
        byte expectedMainCode,
        byte expectedSubCode,
        CancellationToken cancellationToken)
    {
        await _syncLock.WaitAsync(cancellationToken);
        try
        {
            var frame = FinsTcpFrameCodec.BuildCommandFrame(command);
            await WriteBytesAsync(frame, cancellationToken);

            var response = await ReadFinsTcpFrameAsync(cancellationToken);
            if (response.Command != FinsTcpFrameCodec.FinsCommandCode)
            {
                throw new OmronFinsException($"Unexpected FINS/TCP response command: {response.Command}.");
            }

            if (response.ErrorCode != 0)
            {
                throw new OmronFinsException($"FINS/TCP transport error: 0x{response.ErrorCode:X8}.");
            }

            if (response.Payload.Length < 14)
            {
                throw new OmronFinsException("FINS response payload is too short.");
            }

            var responseServiceId = response.Payload[9];
            var mrc = response.Payload[10];
            var src = response.Payload[11];
            var endCode = BinaryPrimitives.ReadUInt16BigEndian(response.Payload.AsSpan(12, 2));

            if (responseServiceId != expectedServiceId)
            {
                throw new OmronFinsException($"Unexpected FINS service id. Expected {expectedServiceId}, got {responseServiceId}.");
            }

            if (mrc != expectedMainCode || src != expectedSubCode)
            {
                throw new OmronFinsException($"Unexpected FINS command echo. Expected {expectedMainCode:X2}{expectedSubCode:X2}, got {mrc:X2}{src:X2}.");
            }

            if (endCode != 0)
            {
                throw new OmronFinsException($"FINS command {mrc:X2}{src:X2} failed. End code: 0x{endCode:X4}.");
            }

            return response.Payload[14..];
        }
        finally
        {
            _syncLock.Release();
        }
    }

    private async Task<FinsTcpFrame> ReadFinsTcpFrameAsync(CancellationToken cancellationToken)
    {
        var header = new byte[FinsTcpFrameCodec.HeaderLength];
        await ReadExactlyAsync(header, cancellationToken);

        var payloadLength = FinsTcpFrameCodec.GetPayloadLength(header);
        if (payloadLength > _options.MaxPayloadLength)
        {
            throw new OmronFinsException($"FINS/TCP payload is too large: {payloadLength}.");
        }

        var payload = new byte[payloadLength];
        if (payloadLength > 0)
        {
            await ReadExactlyAsync(payload, cancellationToken);
        }

        return FinsTcpFrameCodec.Decode(header, payload);
    }

    private async Task ReadExactlyAsync(byte[] buffer, CancellationToken cancellationToken)
    {
        if (_stream is null)
        {
            throw new OmronFinsException("PLC stream is not available.");
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_options.TimeoutMilliseconds);

        await _stream.ReadExactlyAsync(buffer, timeoutCts.Token);
    }

    private async Task WriteBytesAsync(byte[] buffer, CancellationToken cancellationToken)
    {
        if (_stream is null)
        {
            throw new OmronFinsException("PLC stream is not available.");
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_options.TimeoutMilliseconds);

        await _stream.WriteAsync(buffer, timeoutCts.Token);
        await _stream.FlushAsync(timeoutCts.Token);
    }

    private Task DisconnectCoreAsync()
    {
        _stream?.Dispose();
        _client?.Close();
        _client?.Dispose();
        _stream = null;
        _client = null;
        return Task.CompletedTask;
    }

    private static bool TryValidateAddress(PlcAddress address, PlcDataType dataType, out string errorMessage)
    {
        return PlcAddressParser.IsValidForDataType(address, dataType, out errorMessage);
    }

    private static int GetWordCount(PlcAddress address, PlcDataType dataType)
    {
        return dataType switch
        {
            PlcDataType.Bit => 1,
            PlcDataType.Word or PlcDataType.Int or PlcDataType.UInt or PlcDataType.Bcd => 1,
            PlcDataType.DInt or PlcDataType.Real => 2,
            PlcDataType.String => Math.Max(1, address.Length),
            _ => throw new NotSupportedException($"Unsupported PLC data type: {dataType}.")
        };
    }

    private static ushort[] BytesToWords(ReadOnlySpan<byte> bytes, int wordCount)
    {
        var words = new ushort[wordCount];
        for (var i = 0; i < wordCount; i++)
        {
            words[i] = BinaryPrimitives.ReadUInt16BigEndian(bytes.Slice(i * 2, 2));
        }

        return words;
    }

    private static byte[] WordsToBytes(ReadOnlySpan<ushort> words)
    {
        var bytes = new byte[words.Length * 2];
        for (var i = 0; i < words.Length; i++)
        {
            BinaryPrimitives.WriteUInt16BigEndian(bytes.AsSpan(i * 2, 2), words[i]);
        }

        return bytes;
    }

    private byte NextServiceId()
    {
        unchecked
        {
            _serviceId++;
            if (_serviceId == 0)
            {
                _serviceId = 1;
            }

            return _serviceId;
        }
    }
}
