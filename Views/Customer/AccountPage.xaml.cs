using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class AccountPage : ContentPage
{
    readonly AccountViewModel _vm;

    public AccountPage(AccountViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Refresh();
    }
}
