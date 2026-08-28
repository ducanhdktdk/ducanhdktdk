namespace ScadaCJ2M.App.ViewModels;

public sealed record AlarmItemViewModel(
    DateTime Time,
    string Address,
    string Device,
    string Message,
    string State);
