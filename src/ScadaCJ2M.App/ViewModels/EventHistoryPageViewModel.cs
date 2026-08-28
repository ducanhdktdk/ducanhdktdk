using System.Collections.ObjectModel;
using System.Windows.Input;
using ScadaCJ2M.App.Commands;

namespace ScadaCJ2M.App.ViewModels;

public sealed class EventHistoryPageViewModel : PageViewModel
{
    public EventHistoryPageViewModel()
        : base("Lich su su kien")
    {
        Events =
        [
            new EventItemViewModel(DateTime.Now, "Operator", "Login", "Dang nhap he thong"),
            new EventItemViewModel(DateTime.Now, "Operator", "PLC", "San sang ket noi FINS/TCP 192.168.250.1"),
            new EventItemViewModel(DateTime.Now, "System", "Report", "Cho cau hinh template Excel")
        ];

        AddTestEventCommand = new RelayCommand(_ => Events.Insert(0, new EventItemViewModel(DateTime.Now, "Operator", "Start", "Test start/stop motor")));
    }

    public ObservableCollection<EventItemViewModel> Events { get; }

    public ICommand AddTestEventCommand { get; }
}
