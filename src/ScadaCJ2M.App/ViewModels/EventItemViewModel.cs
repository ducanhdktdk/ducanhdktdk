namespace ScadaCJ2M.App.ViewModels;

public sealed record EventItemViewModel(
    DateTime Time,
    string User,
    string EventType,
    string Message);
