namespace ScadaCJ2M.App.ViewModels;

public abstract class PageViewModel : ObservableObject
{
    protected PageViewModel(string title)
    {
        Title = title;
    }

    public string Title { get; }
}
