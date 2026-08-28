using System.Collections.ObjectModel;
using System.Windows.Input;
using ScadaCJ2M.App.Commands;
using ScadaCJ2M.App.Services;

namespace ScadaCJ2M.App.ViewModels;

public sealed class OverviewPageViewModel : PageViewModel
{
    private readonly IScadaRuntimeService _runtime;
    private bool _emergencyStop;
    private string _message = "Ready";

    public OverviewPageViewModel(IScadaRuntimeService runtime)
        : base("Tong quan")
    {
        _runtime = runtime;
        Conveyors =
        [
            new ConveyorViewModel(1, "CIO0.00", "CIO1.00", runtime),
            new ConveyorViewModel(2, "CIO0.01", "CIO1.01", runtime),
            new ConveyorViewModel(3, "CIO0.02", "CIO1.02", runtime),
            new ConveyorViewModel(4, "CIO0.03", "CIO1.03", runtime),
            new ConveyorViewModel(5, "CIO0.04", "CIO1.04", runtime)
        ];

        ToggleEmergencyCommand = new AsyncRelayCommand(_ => ToggleEmergencyAsync());
        RefreshCommand = new AsyncRelayCommand(_ => RefreshAsync());
    }

    public ObservableCollection<ConveyorViewModel> Conveyors { get; }

    public string EmergencyAddress => "CIO0.05";

    public bool EmergencyStop
    {
        get => _emergencyStop;
        private set
        {
            if (SetProperty(ref _emergencyStop, value))
            {
                OnPropertyChanged(nameof(EmergencyText));
                OnPropertyChanged(nameof(EmergencyBrush));
            }
        }
    }

    public string EmergencyText => EmergencyStop ? "DUNG KHAN" : "BINH THUONG";

    public string EmergencyBrush => EmergencyStop ? "#C0392B" : "#1F8A4C";

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand ToggleEmergencyCommand { get; }

    public ICommand RefreshCommand { get; }

    public async Task RefreshAsync()
    {
        foreach (var conveyor in Conveyors)
        {
            await conveyor.RefreshAsync();
        }

        var emergency = await _runtime.ReadAsync(EmergencyAddress, "Bit");
        if (emergency.IsSuccess)
        {
            EmergencyStop = ToBool(emergency.Value);
        }

        Message = emergency.IsSuccess ? "Read overview OK" : emergency.Message;
    }

    private async Task ToggleEmergencyAsync()
    {
        var result = await _runtime.ToggleBitAsync(EmergencyAddress);
        Message = result.Message;
        await RefreshAsync();
    }

    private static bool ToBool(string value)
    {
        return value.Equals("true", StringComparison.OrdinalIgnoreCase) || value == "1";
    }
}
