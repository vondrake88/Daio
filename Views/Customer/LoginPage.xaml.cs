using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class LoginPage : ContentPage
{
    readonly LoginViewModel _vm;

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Email    = "";
        _vm.Password = "";
        _vm.HasError = false;
    }
}
