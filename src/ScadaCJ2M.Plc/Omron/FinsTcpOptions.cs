namespace ScadaCJ2M.Plc.Omron;

public sealed record FinsTcpOptions
{
    public string Host { get; init; } = "192.168.250.1";

    public int Port { get; init; } = 9600;

    public int TimeoutMilliseconds { get; init; } = 3000;

    public int ReadRetryCount { get; init; } = 2;

    public int RetryDelayMilliseconds { get; init; } = 200;

    public bool BlockWritesWhenDisconnected { get; init; } = true;

    public bool RetryWrites { get; init; }

    public int MaxPayloadLength { get; init; } = 65535;

    public byte SourceNetwork { get; init; }

    public byte SourceNode { get; init; } = 10;

    public byte SourceUnit { get; init; }

    public byte DestinationNetwork { get; init; }

    public byte DestinationNode { get; init; } = 1;

    public byte DestinationUnit { get; init; }

    public byte GatewayCount { get; init; } = 2;
}
