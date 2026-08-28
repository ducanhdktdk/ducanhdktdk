using System.Collections.ObjectModel;
using System.Windows.Input;
using ScadaCJ2M.App.Commands;
using ScadaCJ2M.App.Services;

namespace ScadaCJ2M.App.ViewModels;

public sealed class MemoryTestPageViewModel : PageViewModel
{
    private readonly IScadaRuntimeService _runtime;
    private string _newName = "Custom tag";
    private string _newAddress = "D100";
    private string _selectedDataType = "Real";
    private string _newValue = "0";
    private string _message = "Ready";

    public MemoryTestPageViewModel(IScadaRuntimeService runtime)
        : base("Test bo nho PLC")
    {
        _runtime = runtime;
        DataTypes = ["Bit", "Word", "Int", "UInt", "DInt", "Real", "Bcd", "String"];
        Cells =
        [
            new MemoryCellViewModel("CIO bit run 1", "CIO0.00", "Bit", "1", runtime),
            new MemoryCellViewModel("CIO bit run 2", "CIO0.01", "Bit", "1", runtime),
            new MemoryCellViewModel("CIO bit E-Stop", "CIO0.05", "Bit", "1", runtime),
            new MemoryCellViewModel("W word test", "W10", "Word", "123", runtime),
            new MemoryCellViewModel("H word test", "H20", "Word", "456", runtime),
            new MemoryCellViewModel("D int test", "D10", "Int", "100", runtime),
            new MemoryCellViewModel("D uint test", "D12", "UInt", "100", runtime),
            new MemoryCellViewModel("D dint test", "D20", "DInt", "123456", runtime),
            new MemoryCellViewModel("D real can 1", "D100", "Real", "1250.5", runtime),
            new MemoryCellViewModel("D real can 2", "D200", "Real", "980.2", runtime),
            new MemoryCellViewModel("D bcd test", "D300", "Bcd", "1234", runtime),
            new MemoryCellViewModel("D string test", "D400", "String", "TEST", runtime)
        ];

        ReadAllCommand = new AsyncRelayCommand(_ => ReadAllAsync());
        AddCellCommand = new RelayCommand(_ => AddCell());
    }

    public ObservableCollection<MemoryCellViewModel> Cells { get; }

    public string[] DataTypes { get; }

    public string NewName
    {
        get => _newName;
        set => SetProperty(ref _newName, value);
    }

    public string NewAddress
    {
        get => _newAddress;
        set => SetProperty(ref _newAddress, value);
    }

    public string SelectedDataType
    {
        get => _selectedDataType;
        set => SetProperty(ref _selectedDataType, value);
    }

    public string NewValue
    {
        get => _newValue;
        set => SetProperty(ref _newValue, value);
    }

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand ReadAllCommand { get; }

    public ICommand AddCellCommand { get; }

    private async Task ReadAllAsync()
    {
        foreach (var cell in Cells)
        {
            await cell.ReadAsync();
        }

        Message = $"Read all completed: {Cells.Count} cells";
    }

    private void AddCell()
    {
        Cells.Add(new MemoryCellViewModel(NewName, NewAddress, SelectedDataType, NewValue, _runtime));
        Message = $"Added {NewAddress} / {SelectedDataType}";
    }
}
