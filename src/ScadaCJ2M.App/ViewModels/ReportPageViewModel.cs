using System.Windows.Input;
using ScadaCJ2M.App.Commands;

namespace ScadaCJ2M.App.ViewModels;

public sealed class ReportPageViewModel : PageViewModel
{
    private string _selectedMonth = DateTime.Now.Month.ToString();
    private string _selectedYear = DateTime.Now.Year.ToString();
    private string _message = "Chua xuat bao cao";

    public ReportPageViewModel()
        : base("Bao cao")
    {
        ExportCommand = new RelayCommand(_ => Message = $"Da test xuat Excel report_thang_{SelectedMonth}_{SelectedYear}.xlsx");
        PrintCommand = new RelayCommand(_ => Message = $"Da test lenh in bao cao thang {SelectedMonth}/{SelectedYear}");
    }

    public string SelectedMonth
    {
        get => _selectedMonth;
        set => SetProperty(ref _selectedMonth, value);
    }

    public string SelectedYear
    {
        get => _selectedYear;
        set => SetProperty(ref _selectedYear, value);
    }

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand ExportCommand { get; }

    public ICommand PrintCommand { get; }
}
