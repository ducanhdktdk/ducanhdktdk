using System.Windows.Input;
using ScadaCJ2M.App.Commands;
using ScadaCJ2M.App.Services;
using ScadaCJ2M.Plc.Omron;

namespace ScadaCJ2M.App.ViewModels;

public sealed class SettingsPageViewModel : PageViewModel
{
    private readonly IScadaRuntimeService _runtime;
    private string _ipAddress = "192.168.250.1";
    private string _port = "9600";
    private string _sourceNode = "10";
    private string _destinationNode = "1";
    private string _timeoutMilliseconds = "3000";
    private string _message = "Dang o che do Mock";

    public SettingsPageViewModel(IScadaRuntimeService runtime)
        : base("Cau hinh ket noi")
    {
        _runtime = runtime;
        ValidateConfigCommand = new RelayCommand(_ => ValidateConfig());
        UseMockCommand = new AsyncRelayCommand(_ => UseMockAsync());
        ConnectFinsCommand = new AsyncRelayCommand(_ => ConnectFinsAsync());
        DisconnectCommand = new AsyncRelayCommand(_ => DisconnectAsync());
    }

    public string IpAddress
    {
        get => _ipAddress;
        set => SetProperty(ref _ipAddress, value);
    }

    public string Port
    {
        get => _port;
        set => SetProperty(ref _port, value);
    }

    public string SourceNode
    {
        get => _sourceNode;
        set => SetProperty(ref _sourceNode, value);
    }

    public string DestinationNode
    {
        get => _destinationNode;
        set => SetProperty(ref _destinationNode, value);
    }

    public string TimeoutMilliseconds
    {
        get => _timeoutMilliseconds;
        set => SetProperty(ref _timeoutMilliseconds, value);
    }

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand ValidateConfigCommand { get; }

    public ICommand UseMockCommand { get; }

    public ICommand ConnectFinsCommand { get; }

    public ICommand DisconnectCommand { get; }

    public FinsTcpOptions CreateOptions()
    {
        return new FinsTcpOptions
        {
            Host = IpAddress,
            Port = int.Parse(Port, System.Globalization.CultureInfo.InvariantCulture),
            SourceNode = byte.Parse(SourceNode, System.Globalization.CultureInfo.InvariantCulture),
            DestinationNode = byte.Parse(DestinationNode, System.Globalization.CultureInfo.InvariantCulture),
            TimeoutMilliseconds = int.Parse(TimeoutMilliseconds, System.Globalization.CultureInfo.InvariantCulture)
        };
    }

    private void ValidateConfig()
    {
        try
        {
            var options = CreateOptions();
            Message = $"Config OK: {options.Host}:{options.Port}, node PC={options.SourceNode}, PLC={options.DestinationNode}";
        }
        catch (Exception ex)
        {
            Message = $"Config loi: {ex.Message}";
        }
    }

    private async Task UseMockAsync()
    {
        await _runtime.UseMockAsync();
        Message = "Da chuyen sang che do Mock";
    }

    private async Task ConnectFinsAsync()
    {
        try
        {
            var options = CreateOptions();
            await _runtime.ConnectFinsAsync(options);
            Message = $"Da ket noi FINS/TCP {options.Host}:{options.Port}";
        }
        catch (Exception ex)
        {
            Message = $"Ket noi FINS/TCP loi: {ex.Message}";
        }
    }

    private async Task DisconnectAsync()
    {
        await _runtime.DisconnectAsync();
        Message = "Da ngat ket noi PLC";
    }
}
