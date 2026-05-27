using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class RegisterViewModel : BaseViewModel
{
    readonly IAuthService _auth;
    readonly INavigationService _nav;

    string _name = "";
    string _email = "";
    string _phone = "";
    string _password = "";
    string _confirmPassword = "";
    string _errorMessage = "";
    bool _hasError;

    public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
    public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
    public string Phone { get => _phone; set { _phone = value; OnPropertyChanged(); } }
    public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }
    public string ConfirmPassword { get => _confirmPassword; set { _confirmPassword = value; OnPropertyChanged(); } }
    public string ErrorMessage { get => _errorMessage; set { _errorMessage = value; OnPropertyChanged(); } }
    public bool HasError { get => _hasError; set { _hasError = value; OnPropertyChanged(); } }

    public ICommand RegisterCommand { get; }
    public ICommand GoToLoginCommand { get; }

    public RegisterViewModel(IAuthService authService, INavigationService navigationService)
    {
        Title = "Înregistrare";
        _auth = authService;
        _nav = navigationService;

        RegisterCommand = new Command(async () => await RegisterAsync(), () => !IsBusy);
        GoToLoginCommand = new Command(async () => await _nav.NavigateToAsync("customer/login"));
    }

    async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Phone))
        {
            ErrorMessage = "Completați toate câmpurile obligatorii.";
            HasError = true;
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Parolele nu coincid.";
            HasError = true;
            return;
        }

        IsBusy = true;
        HasError = false;
        try
        {
            var success = await _auth.RegisterAsync(Name, Email, Password, Phone);
            if (success)
                await Shell.Current.GoToAsync("//account");
            else
            {
                ErrorMessage = "Adresa de email este deja înregistrată.";
                HasError = true;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
