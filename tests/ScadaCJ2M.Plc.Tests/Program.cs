using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using ScadaCJ2M.Core.Plc;
using ScadaCJ2M.Plc.Omron;

static void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{name}: expected '{expected}', actual '{actual}'.");
    }
}

static void AssertTrue(bool condition, string name)
{
    if (!condition)
    {
        throw new InvalidOperationException($"{name}: expected true.");
    }
}

static void AssertBytes(byte[] expected, byte[] actual, string name)
{
    if (!expected.SequenceEqual(actual))
    {
        throw new InvalidOperationException(
            $"{name}: expected {Convert.ToHexString(expected)}, actual {Convert.ToHexString(actual)}.");
    }
}

static void AssertThrows<TException>(Action action, string name)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException($"{name}: expected exception {typeof(TException).Name}.");
}

await RunFrameBuilderTests();
await RunDriverRuntimeTests();

Console.WriteLine("ScadaCJ2M.Plc.Tests passed.");

static Task RunFrameBuilderTests()
{
    var options = new FinsTcpOptions
    {
        SourceNode = 10,
        DestinationNode = 1
    };

    var handshake = FinsTcpFrameCodec.BuildHandshakeFrame(options.SourceNode);
    AssertBytes(
        [
            0x46, 0x49, 0x4E, 0x53,
            0x00, 0x00, 0x00, 0x0C,
            0x00, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x0A
        ],
        handshake,
        "handshake frame");

    var readD100 = FinsMemoryCommandBuilder.BuildReadCommand(
        options,
        serviceId: 0x22,
        new PlcAddress(MemoryArea.DataMemory, 100),
        count: 2,
        bitAccess: false);

    AssertBytes(
        [
            0x80, 0x00, 0x02, 0x00, 0x01, 0x00, 0x00, 0x0A, 0x00, 0x22,
            0x01, 0x01,
            0x82, 0x00, 0x64, 0x00,
            0x00, 0x02
        ],
        readD100,
        "read D100 two words");

    var readW10Bit1 = FinsMemoryCommandBuilder.BuildReadCommand(
        options,
        serviceId: 0x23,
        new PlcAddress(MemoryArea.Work, 10, 1),
        count: 1,
        bitAccess: true);

    AssertBytes(
        [
            0x80, 0x00, 0x02, 0x00, 0x01, 0x00, 0x00, 0x0A, 0x00, 0x23,
            0x01, 0x01,
            0x31, 0x00, 0x0A, 0x01,
            0x00, 0x01
        ],
        readW10Bit1,
        "read W10.01 bit");

    var writeH20 = FinsMemoryCommandBuilder.BuildWriteCommand(
        options,
        serviceId: 0x24,
        new PlcAddress(MemoryArea.Holding, 20),
        count: 1,
        bitAccess: false,
        payload: [0x12, 0x34]);

    AssertBytes(
        [
            0x80, 0x00, 0x02, 0x00, 0x01, 0x00, 0x00, 0x0A, 0x00, 0x24,
            0x01, 0x02,
            0xB2, 0x00, 0x14, 0x00,
            0x00, 0x01,
            0x12, 0x34
        ],
        writeH20,
        "write H20 word");

    var tcpFrame = FinsTcpFrameCodec.BuildCommandFrame(readD100);
    AssertEqual(34, tcpFrame.Length, "tcp command frame length");
    AssertBytes([0x46, 0x49, 0x4E, 0x53], tcpFrame[..4], "tcp command header");
    AssertBytes([0x00, 0x00, 0x00, 0x1A], tcpFrame[4..8], "tcp command length");
    AssertBytes([0x00, 0x00, 0x00, 0x02], tcpFrame[8..12], "tcp command code");
    AssertBytes([0x00, 0x00, 0x00, 0x00], tcpFrame[12..16], "tcp command error code");
    AssertBytes(readD100, tcpFrame[16..], "tcp command payload");

    var responseHeader = new byte[]
    {
        0x46, 0x49, 0x4E, 0x53,
        0x00, 0x00, 0x00, 0x0C,
        0x00, 0x00, 0x00, 0x02,
        0x00, 0x00, 0x00, 0x00
    };
    var response = FinsTcpFrameCodec.Decode(responseHeader, [0x80, 0x00, 0x02, 0x00]);
    AssertEqual(2, response.Command, "decoded response command");
    AssertEqual(0, response.ErrorCode, "decoded response error code");
    AssertBytes([0x80, 0x00, 0x02, 0x00], response.Payload, "decoded response payload");

    AssertThrows<OmronFinsException>(
        () => FinsTcpFrameCodec.Decode([0x42, 0x41, 0x44, 0x21, 0, 0, 0, 8, 0, 0, 0, 2, 0, 0, 0, 0], []),
        "invalid header");

    return Task.CompletedTask;
}

static async Task RunDriverRuntimeTests()
{
    await TestReadRealThroughFakeServer();
    await TestWriteWordThroughFakeServer();
    await TestReadBitThroughFakeServer();
    await TestWriteBitThroughFakeServer();
    await TestFinsEndCodeFailure();
    await TestServiceIdMismatchFailure();
    await TestCommandEchoMismatchFailure();
    await TestWriteLockWhenDisconnected();
    await TestReadRetryReconnect();
    await TestReadTimeoutRetry();
}

static async Task TestReadRealThroughFakeServer()
{
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
        FakeFinsTcpServer.CreateFinsSuccessResponse(request, [0x3F, 0x80, 0x00, 0x00]));

    await using var driver = CreateDriver(server.Port);
    var result = await driver.ReadAsync(new PlcAddress(MemoryArea.DataMemory, 100), PlcDataType.Real);

    AssertTrue(result.IsSuccess, "read real succeeds");
    AssertTrue(Math.Abs((float)result.Value! - 1.0f) < 0.0001f, "read real value");
    AssertEqual(1, server.CommandCount, "read command count");
}

static async Task TestWriteWordThroughFakeServer()
{
    byte[]? capturedRequest = null;
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
    {
        capturedRequest = request;
        return FakeFinsTcpServer.CreateFinsSuccessResponse(request, []);
    });

    await using var driver = CreateDriver(server.Port);
    await driver.ConnectAsync();
    var result = await driver.WriteAsync(new PlcAddress(MemoryArea.Holding, 20), PlcDataType.Word, (ushort)0x1234);

    AssertTrue(result.IsSuccess, "write word succeeds");
    AssertTrue(capturedRequest is not null, "captured write request");
    AssertEqual((byte)0x01, capturedRequest![10], "write mrc");
    AssertEqual((byte)0x02, capturedRequest[11], "write src");
    AssertBytes([0xB2, 0x00, 0x14, 0x00], capturedRequest[12..16], "write H20 address");
    AssertBytes([0x12, 0x34], capturedRequest[^2..], "write word payload");
}

static async Task TestFinsEndCodeFailure()
{
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
        FakeFinsTcpServer.CreateFinsResponse(request, endCode: 0x0205, []));

    await using var driver = CreateDriver(server.Port);
    var result = await driver.ReadAsync(new PlcAddress(MemoryArea.Work, 10), PlcDataType.Word);

    AssertTrue(!result.IsSuccess, "end code failure result");
    AssertTrue(result.ErrorMessage?.Contains("0x0205", StringComparison.Ordinal) == true, "end code message");
}

static async Task TestReadBitThroughFakeServer()
{
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
        FakeFinsTcpServer.CreateFinsSuccessResponse(request, [0x01]));

    await using var driver = CreateDriver(server.Port);
    var result = await driver.ReadAsync(new PlcAddress(MemoryArea.Work, 10, 1), PlcDataType.Bit);

    AssertTrue(result.IsSuccess, "read bit succeeds");
    AssertEqual(true, result.Value, "read bit value");
}

static async Task TestWriteBitThroughFakeServer()
{
    byte[]? capturedRequest = null;
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
    {
        capturedRequest = request;
        return FakeFinsTcpServer.CreateFinsSuccessResponse(request, []);
    });

    await using var driver = CreateDriver(server.Port);
    await driver.ConnectAsync();
    var result = await driver.WriteAsync(new PlcAddress(MemoryArea.Work, 10, 1), PlcDataType.Bit, true);

    AssertTrue(result.IsSuccess, "write bit succeeds");
    AssertTrue(capturedRequest is not null, "captured bit write request");
    AssertEqual((byte)0x31, capturedRequest![12], "write bit W area");
    AssertBytes([0x00, 0x0A, 0x01], capturedRequest[13..16], "write bit address");
    AssertEqual((byte)0x01, capturedRequest[^1], "write bit payload");
}

static async Task TestServiceIdMismatchFailure()
{
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
        FakeFinsTcpServer.CreateFinsResponse(request, 0, [], serviceIdOverride: 0x7F));

    await using var driver = CreateDriver(server.Port);
    var result = await driver.ReadAsync(new PlcAddress(MemoryArea.Work, 10), PlcDataType.Word);

    AssertTrue(!result.IsSuccess, "service id mismatch result");
    AssertTrue(result.ErrorMessage?.Contains("service id", StringComparison.OrdinalIgnoreCase) == true, "service id mismatch message");
}

static async Task TestCommandEchoMismatchFailure()
{
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
        FakeFinsTcpServer.CreateFinsResponse(request, 0, [], subCodeOverride: 0x7F));

    await using var driver = CreateDriver(server.Port);
    var result = await driver.ReadAsync(new PlcAddress(MemoryArea.Work, 10), PlcDataType.Word);

    AssertTrue(!result.IsSuccess, "command echo mismatch result");
    AssertTrue(result.ErrorMessage?.Contains("command echo", StringComparison.OrdinalIgnoreCase) == true, "command echo mismatch message");
}

static async Task TestWriteLockWhenDisconnected()
{
    await using var driver = CreateDriver(port: 9);
    var result = await driver.WriteAsync(new PlcAddress(MemoryArea.Work, 10, 1), PlcDataType.Bit, true);

    AssertTrue(!result.IsSuccess, "write lock disconnected result");
    AssertTrue(result.ErrorMessage?.Contains("locked", StringComparison.OrdinalIgnoreCase) == true, "write lock message");
}

static async Task TestReadRetryReconnect()
{
    var firstCommand = true;
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
    {
        if (firstCommand)
        {
            firstCommand = false;
            return null;
        }

        return FakeFinsTcpServer.CreateFinsSuccessResponse(request, [0x12, 0x34]);
    });

    await using var driver = CreateDriver(server.Port);
    var result = await driver.ReadAsync(new PlcAddress(MemoryArea.DataMemory, 200), PlcDataType.Word);

    AssertTrue(result.IsSuccess, "read retry succeeds");
    AssertEqual((ushort)0x1234, result.Value, "read retry value");
    AssertEqual(2, server.CommandCount, "read retry command count");
}

static async Task TestReadTimeoutRetry()
{
    var firstCommand = true;
    await using var server = await FakeFinsTcpServer.StartAsync(request =>
    {
        if (firstCommand)
        {
            firstCommand = false;
            Thread.Sleep(1500);
        }

        return FakeFinsTcpServer.CreateFinsSuccessResponse(request, [0x56, 0x78]);
    });

    await using var driver = CreateDriver(server.Port);
    var result = await driver.ReadAsync(new PlcAddress(MemoryArea.DataMemory, 201), PlcDataType.Word);

    AssertTrue(result.IsSuccess, "timeout retry succeeds");
    AssertEqual((ushort)0x5678, result.Value, "timeout retry value");
    AssertEqual(2, server.CommandCount, "timeout retry command count");
}

static OmronFinsTcpDriver CreateDriver(int port)
{
    return new OmronFinsTcpDriver(new FinsTcpOptions
    {
        Host = IPAddress.Loopback.ToString(),
        Port = port,
        TimeoutMilliseconds = 1000,
        RetryDelayMilliseconds = 10,
        ReadRetryCount = 1,
        SourceNode = 10,
        DestinationNode = 1
    });
}

sealed class FakeFinsTcpServer : IAsyncDisposable
{
    private readonly TcpListener _listener;
    private readonly Func<byte[], byte[]?> _handleCommand;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _serverTask;
    private int _commandCount;

    private FakeFinsTcpServer(TcpListener listener, Func<byte[], byte[]?> handleCommand)
    {
        _listener = listener;
        _handleCommand = handleCommand;
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _serverTask = Task.Run(AcceptLoopAsync);
    }

    public int Port { get; }

    public int CommandCount => _commandCount;

    public static Task<FakeFinsTcpServer> StartAsync(Func<byte[], byte[]?> handleCommand)
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return Task.FromResult(new FakeFinsTcpServer(listener, handleCommand));
    }

    public static byte[] CreateFinsSuccessResponse(byte[] request, byte[] data)
    {
        return CreateFinsResponse(request, 0, data);
    }

    public static byte[] CreateFinsResponse(
        byte[] request,
        ushort endCode,
        byte[] data,
        byte? serviceIdOverride = null,
        byte? mainCodeOverride = null,
        byte? subCodeOverride = null)
    {
        var payload = new byte[14 + data.Length];
        request.AsSpan(0, 10).CopyTo(payload);
        payload[9] = serviceIdOverride ?? request[9];
        payload[10] = mainCodeOverride ?? request[10];
        payload[11] = subCodeOverride ?? request[11];
        BinaryPrimitives.WriteUInt16BigEndian(payload.AsSpan(12, 2), endCode);
        data.CopyTo(payload.AsSpan(14));
        return FinsTcpFrameCodec.BuildCommandFrame(payload);
    }

    public async ValueTask DisposeAsync()
    {
        _cts.Cancel();
        _listener.Stop();

        try
        {
            await _serverTask;
        }
        catch (OperationCanceledException)
        {
        }
        catch (SocketException)
        {
        }

        _cts.Dispose();
    }

    private async Task AcceptLoopAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            var client = await _listener.AcceptTcpClientAsync(_cts.Token);
            _ = Task.Run(() => HandleClientAsync(client), _cts.Token);
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using var _ = client;
        var stream = client.GetStream();

        var handshake = await ReadFrameAsync(stream, _cts.Token);
        if (handshake is null)
        {
            return;
        }

        await stream.WriteAsync(CreateHandshakeResponse(), _cts.Token);

        while (!_cts.IsCancellationRequested)
        {
            var commandFrame = await ReadFrameAsync(stream, _cts.Token);
            if (commandFrame is null)
            {
                return;
            }

            var request = commandFrame[16..];
            Interlocked.Increment(ref _commandCount);
            var response = _handleCommand(request);
            if (response is null)
            {
                client.Close();
                return;
            }

            try
            {
                await stream.WriteAsync(response, _cts.Token);
            }
            catch (IOException)
            {
                return;
            }
            catch (SocketException)
            {
                return;
            }
        }
    }

    private static byte[] CreateHandshakeResponse()
    {
        var payload = new byte[8];
        return BuildTcpFrame(command: 1, errorCode: 0, payload);
    }

    private static byte[] BuildTcpFrame(int command, int errorCode, byte[] payload)
    {
        var frame = new byte[16 + payload.Length];
        frame[0] = (byte)'F';
        frame[1] = (byte)'I';
        frame[2] = (byte)'N';
        frame[3] = (byte)'S';
        BinaryPrimitives.WriteInt32BigEndian(frame.AsSpan(4), 8 + payload.Length);
        BinaryPrimitives.WriteInt32BigEndian(frame.AsSpan(8), command);
        BinaryPrimitives.WriteInt32BigEndian(frame.AsSpan(12), errorCode);
        payload.CopyTo(frame.AsSpan(16));
        return frame;
    }

    private static async Task<byte[]?> ReadFrameAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        var header = new byte[16];
        var ok = await TryReadExactlyAsync(stream, header, cancellationToken);
        if (!ok)
        {
            return null;
        }

        var payloadLength = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(4, 4)) - 8;
        var payload = new byte[payloadLength];
        if (payloadLength > 0)
        {
            ok = await TryReadExactlyAsync(stream, payload, cancellationToken);
            if (!ok)
            {
                return null;
            }
        }

        var frame = new byte[header.Length + payload.Length];
        header.CopyTo(frame, 0);
        payload.CopyTo(frame, header.Length);
        return frame;
    }

    private static async Task<bool> TryReadExactlyAsync(NetworkStream stream, byte[] buffer, CancellationToken cancellationToken)
    {
        try
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken);
            return true;
        }
        catch (EndOfStreamException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
}
