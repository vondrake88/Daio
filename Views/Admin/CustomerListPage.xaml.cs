using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class CustomerListPage : ContentPage
{
    readonly CustomerListViewModel _vm;

    public CustomerListPage(CustomerListViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.InitializeAsync();
    }
}
