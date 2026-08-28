using System.Collections.ObjectModel;
using ScadaCJ2M.App.Services;

namespace ScadaCJ2M.App.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    private NavigationItemViewModel? _selectedPage;
    private readonly ScadaRuntimeService _runtime = new();

    public MainWindowViewModel()
    {
        _runtime.StatusChanged += (_, _) => OnPropertyChanged(nameof(PlcStatus));

        Pages =
        [
            new("Tong quan", "Overview", new OverviewPageViewModel(_runtime)),
            new("Test bo nho", "MemoryTest", new MemoryTestPageViewModel(_runtime)),
            new("Can bang tai", "Weighing", new WeighingPageViewModel(_runtime)),
            new("Canh bao", "Alarms", new AlarmPageViewModel()),
            new("Su kien", "Events", new EventHistoryPageViewModel()),
            new("Bao cao", "Reports", new ReportPageViewModel()),
            new("Cau hinh IP", "Settings", new SettingsPageViewModel(_runtime)),
            new("Dang nhap", "Login", new LoginPageViewModel())
        ];

        _selectedPage = Pages[0];
    }

    public ObservableCollection<NavigationItemViewModel> Pages { get; }

    public NavigationItemViewModel? SelectedPage
    {
        get => _selectedPage;
        set
        {
            if (SetProperty(ref _selectedPage, value))
            {
                OnPropertyChanged(nameof(CurrentPage));
            }
        }
    }

    public PageViewModel? CurrentPage => SelectedPage?.Page;

    public string PlcStatus => _runtime.ConnectionStatus;

    public string DatabaseStatus => "DB: Chua ket noi";

    public string CurrentUser => "Operator";
}
