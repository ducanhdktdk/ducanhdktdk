using System.Windows;
using ScadaCJ2M.App.ViewModels;

namespace ScadaCJ2M.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
