using System.Windows.Input;
using ScadaCJ2M.App.Commands;
using ScadaCJ2M.App.Services;

namespace ScadaCJ2M.App.ViewModels;

public sealed class ConveyorViewModel : ObservableObject
{
    private readonly IScadaRuntimeService _runtime;
    private bool _isRunning;
    private bool _isFaulted;
    private string _message = "Ready";

    public ConveyorViewModel(int number, string runAddress, string faultAddress, IScadaRuntimeService runtime)
    {
        Number = number;
        Name = $"Bang tai {number}";
        RunAddress = runAddress;
        FaultAddress = faultAddress;
        _runtime = runtime;
        ToggleRunCommand = new AsyncRelayCommand(_ => ToggleRunAsync());
        ToggleFaultCommand = new AsyncRelayCommand(_ => ToggleFaultAsync());
        RefreshCommand = new AsyncRelayCommand(_ => RefreshAsync());
    }

    public int Number { get; }

    public string Name { get; }

    public string RunAddress { get; }

    public string FaultAddress { get; }

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (SetProperty(ref _isRunning, value))
            {
                OnStatusChanged();
            }
        }
    }

    public bool IsFaulted
    {
        get => _isFaulted;
        private set
        {
            if (SetProperty(ref _isFaulted, value))
            {
                OnStatusChanged();
            }
        }
    }

    public string StatusText => IsFaulted ? "LOI" : IsRunning ? "DANG CHAY" : "DUNG";

    public string StatusBrush => IsFaulted ? "#C0392B" : IsRunning ? "#1F8A4C" : "#7A8794";

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand ToggleRunCommand { get; }

    public ICommand ToggleFaultCommand { get; }

    public ICommand RefreshCommand { get; }

    public async Task RefreshAsync()
    {
        var run = await _runtime.ReadAsync(RunAddress, "Bit");
        var fault = await _runtime.ReadAsync(FaultAddress, "Bit");

        if (run.IsSuccess)
        {
            IsRunning = ToBool(run.Value);
        }

        if (fault.IsSuccess)
        {
            IsFaulted = ToBool(fault.Value);
        }

        Message = run.IsSuccess && fault.IsSuccess ? "Read OK" : $"{run.Message}; {fault.Message}";
    }

    private async Task ToggleRunAsync()
    {
        var result = await _runtime.ToggleBitAsync(RunAddress);
        Message = result.Message;
        await RefreshAsync();
    }

    private async Task ToggleFaultAsync()
    {
        var result = await _runtime.ToggleBitAsync(FaultAddress);
        Message = result.Message;
        await RefreshAsync();
    }

    private void OnStatusChanged()
    {
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(StatusBrush));
    }

    private static bool ToBool(string value)
    {
        return value.Equals("true", StringComparison.OrdinalIgnoreCase) || value == "1";
    }
}
