using System.Windows.Input;
using ScadaCJ2M.App.Commands;

namespace ScadaCJ2M.App.ViewModels;

public sealed class LoginPageViewModel : PageViewModel
{
    private string _userName = "Operator";
    private string _selectedRole = "Operator";
    private string _message = "Dang dung tai khoan test";

    public LoginPageViewModel()
        : base("Dang nhap")
    {
        Roles = ["Admin", "Operator"];
        LoginCommand = new RelayCommand(_ => Message = $"Dang nhap test: {UserName} / {SelectedRole}");
        LogoutCommand = new RelayCommand(_ => Message = "Da dang xuat test");
    }

    public string[] Roles { get; }

    public string UserName
    {
        get => _userName;
        set => SetProperty(ref _userName, value);
    }

    public string SelectedRole
    {
        get => _selectedRole;
        set => SetProperty(ref _selectedRole, value);
    }

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand LoginCommand { get; }

    public ICommand LogoutCommand { get; }
}
