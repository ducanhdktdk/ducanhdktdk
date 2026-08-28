using System.Windows.Input;
using ScadaCJ2M.App.Commands;
using ScadaCJ2M.App.Services;

namespace ScadaCJ2M.App.ViewModels;

public sealed class MemoryCellViewModel : ObservableObject
{
    private readonly IScadaRuntimeService _runtime;
    private string _valueToWrite;
    private string _lastReadValue = "-";
    private string _message = "Ready";

    public MemoryCellViewModel(string name, string address, string dataType, string initialValue, IScadaRuntimeService runtime)
    {
        Name = name;
        Address = address;
        DataType = dataType;
        _valueToWrite = initialValue;
        _runtime = runtime;
        ReadCommand = new AsyncRelayCommand(_ => ReadAsync());
        WriteCommand = new AsyncRelayCommand(_ => WriteAsync());
    }

    public string Name { get; }

    public string Address { get; }

    public string DataType { get; }

    public string ValueToWrite
    {
        get => _valueToWrite;
        set => SetProperty(ref _valueToWrite, value);
    }

    public string LastReadValue
    {
        get => _lastReadValue;
        private set => SetProperty(ref _lastReadValue, value);
    }

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand ReadCommand { get; }

    public ICommand WriteCommand { get; }

    public async Task ReadAsync()
    {
        var result = await _runtime.ReadAsync(Address, DataType);
        if (result.IsSuccess)
        {
            LastReadValue = result.Value;
        }

        Message = result.Message;
    }

    public async Task WriteAsync()
    {
        var result = await _runtime.WriteAsync(Address, DataType, ValueToWrite);
        Message = result.Message;

        if (result.IsSuccess)
        {
            await ReadAsync();
        }
    }
}
