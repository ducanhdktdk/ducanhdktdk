using ScadaCJ2M.App.Services;

namespace ScadaCJ2M.App.ViewModels;

public sealed class ScaleViewModel : ObservableObject
{
    private readonly IScadaRuntimeService _runtime;
    private decimal _instantWeight;
    private decimal _totalWeight;
    private decimal _shiftWeight;
    private decimal _dayWeight;

    public ScaleViewModel(int scaleNo, string instantAddress, string totalAddress, string shiftAddress, string dayAddress, IScadaRuntimeService runtime)
    {
        ScaleNo = scaleNo;
        Name = $"Can bang tai {scaleNo}";
        InstantAddress = instantAddress;
        TotalAddress = totalAddress;
        ShiftAddress = shiftAddress;
        DayAddress = dayAddress;
        _runtime = runtime;
    }

    public int ScaleNo { get; }

    public string Name { get; }

    public string InstantAddress { get; }

    public string TotalAddress { get; }

    public string ShiftAddress { get; }

    public string DayAddress { get; }

    public decimal InstantWeight
    {
        get => _instantWeight;
        private set => SetProperty(ref _instantWeight, value);
    }

    public decimal TotalWeight
    {
        get => _totalWeight;
        private set => SetProperty(ref _totalWeight, value);
    }

    public decimal ShiftWeight
    {
        get => _shiftWeight;
        private set => SetProperty(ref _shiftWeight, value);
    }

    public decimal DayWeight
    {
        get => _dayWeight;
        private set => SetProperty(ref _dayWeight, value);
    }

    public async Task RefreshAsync()
    {
        InstantWeight = await ReadDecimalAsync(InstantAddress);
        TotalWeight = await ReadDecimalAsync(TotalAddress);
        ShiftWeight = await ReadDecimalAsync(ShiftAddress);
        DayWeight = await ReadDecimalAsync(DayAddress);
    }

    private async Task<decimal> ReadDecimalAsync(string address)
    {
        var result = await _runtime.ReadAsync(address, "Real");
        return result.IsSuccess
            ? Convert.ToDecimal(result.Value, System.Globalization.CultureInfo.InvariantCulture)
            : 0;
    }
}
