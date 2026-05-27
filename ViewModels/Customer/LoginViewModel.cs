using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class LoginViewModel : BaseViewModel
{
    readonly IAuthService _auth;
    readonly INavigationService _nav;

    string _email = "";
    string _password = "";
    string _errorMessage = "";
    bool _hasError;

    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public bool HasError
    {
        get => _hasError;
        set { _hasError = value; OnPropertyChanged(); }
    }

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }
    public ICommand ContinueAsGuestCommand { get; }

    public LoginViewModel(IAuthService authService, INavigationService navigationService)
    {
        Title = "Autentificare";
        _auth = authService;
        _nav = navigationService;

        LoginCommand = new Command(async () => await LoginAsync(), () => !IsBusy);
        GoToRegisterCommand = new Command(async () => await _nav.NavigateToAsync("customer/register"));
        ContinueAsGuestCommand = new Command(async () => await _nav.GoBackAsync());
    }

    async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Completați email-ul și parola.";
            HasError = true;
            return;
        }

        IsBusy = true;
        HasError = false;
        try
        {
            var success = await _auth.LoginAsync(Email, Password);
            if (success)
            {
                var role = _auth.CurrentRole;
                if (role == UserRole.Admin || role == UserRole.Staff)
                {
                    var adminShell = IPlatformApplication.Current!.Services.GetRequiredService<AdminShell>();
                    Application.Current!.Windows[0].Page = adminShell;
                    await adminShell.RefreshBadgeAsync();
                }
                else
                {
                    await Shell.Current.GoToAsync("..");
                }
            }
            else
            {
                ErrorMessage = "Email sau parolă incorectă.";
                HasError = true;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
