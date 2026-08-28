using System.Collections.ObjectModel;
using System.Windows.Input;
using ScadaCJ2M.App.Commands;
using ScadaCJ2M.App.Services;

namespace ScadaCJ2M.App.ViewModels;

public sealed class WeighingPageViewModel : PageViewModel
{
    public WeighingPageViewModel(IScadaRuntimeService runtime)
        : base("Can bang tai")
    {
        Scales =
        [
            new ScaleViewModel(1, "D100", "D102", "D104", "D106", runtime),
            new ScaleViewModel(2, "D200", "D202", "D204", "D206", runtime)
        ];

        RefreshCommand = new AsyncRelayCommand(_ => RefreshAsync());
        TakeSnapshotCommand = new AsyncRelayCommand(_ => TakeSnapshotAsync());
    }

    public ObservableCollection<ScaleViewModel> Scales { get; }

    public ObservableCollection<string> Snapshots { get; } = [];

    public ICommand RefreshCommand { get; }

    public ICommand TakeSnapshotCommand { get; }

    private async Task RefreshAsync()
    {
        foreach (var scale in Scales)
        {
            await scale.RefreshAsync();
        }
    }

    private async Task TakeSnapshotAsync()
    {
        await RefreshAsync();
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        foreach (var scale in Scales)
        {
            Snapshots.Insert(0, $"{now} - {scale.Name}: instant={scale.InstantWeight}, total={scale.TotalWeight}, shift={scale.ShiftWeight}, day={scale.DayWeight}");
        }
    }
}
