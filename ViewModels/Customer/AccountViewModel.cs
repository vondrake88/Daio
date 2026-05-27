using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class AccountViewModel : BaseViewModel
{
    readonly IAuthService _auth;
    readonly INavigationService _nav;

    public bool IsAuthenticated    => _auth.IsAuthenticated;
    public bool IsNotAuthenticated => !_auth.IsAuthenticated;
    public string UserName  => _auth.CurrentUser?.Name  ?? "";
    public string UserEmail => _auth.CurrentUser?.Email ?? "";

    public ICommand LoginCommand      { get; }
    public ICommand RegisterCommand   { get; }
    public ICommand MyRequestsCommand { get; }
    public ICommand FavoritesCommand  { get; }
    public ICommand LogoutCommand     { get; }

    public AccountViewModel(IAuthService authService, INavigationService navigationService)
    {
        Title = "Contul Meu";
        _auth = authService;
        _nav  = navigationService;

        LoginCommand      = new Command(async () => await _nav.NavigateToAsync("customer/login"));
        RegisterCommand   = new Command(async () => await _nav.NavigateToAsync("customer/register"));
        MyRequestsCommand = new Command(async () => await _nav.NavigateToAsync("customer/myquotes"));
        FavoritesCommand  = new Command(async () => await _nav.NavigateToAsync("customer/favorites"));

        LogoutCommand = new Command(() =>
        {
            _auth.LogoutAsync();
            Refresh();
        });
    }

    public void Refresh()
    {
        OnPropertyChanged(nameof(IsAuthenticated));
        OnPropertyChanged(nameof(IsNotAuthenticated));
        OnPropertyChanged(nameof(UserName));
        OnPropertyChanged(nameof(UserEmail));
    }
}
