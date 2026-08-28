using System.Collections.ObjectModel;
using System.Windows.Input;
using ScadaCJ2M.App.Commands;

namespace ScadaCJ2M.App.ViewModels;

public sealed class AlarmPageViewModel : PageViewModel
{
    private string _popupMessage = "Khong co alarm moi";

    public AlarmPageViewModel()
        : base("Canh bao")
    {
        Alarms =
        [
            new AlarmItemViewModel(DateTime.Now, "CIO1.00", "Bang tai 1", "Loi dong co", "Cleared"),
            new AlarmItemViewModel(DateTime.Now, "CIO0.05", "He thong", "Day giat dung khan", "Cleared"),
            new AlarmItemViewModel(DateTime.Now, "D100", "Can 1", "Can vuot nguong HiHi", "Cleared")
        ];

        TriggerTestAlarmCommand = new RelayCommand(_ => TriggerTestAlarm());
        ClearPopupCommand = new RelayCommand(_ => PopupMessage = "Khong co alarm moi");
    }

    public ObservableCollection<AlarmItemViewModel> Alarms { get; }

    public string PopupMessage
    {
        get => _popupMessage;
        private set => SetProperty(ref _popupMessage, value);
    }

    public ICommand TriggerTestAlarmCommand { get; }

    public ICommand ClearPopupCommand { get; }

    private void TriggerTestAlarm()
    {
        var alarm = new AlarmItemViewModel(DateTime.Now, "CIO1.00", "Bang tai 1", "Loi dong co ON", "Active");
        Alarms.Insert(0, alarm);
        PopupMessage = $"{alarm.Time:HH:mm:ss} - {alarm.Device}: {alarm.Message}";
    }
}
