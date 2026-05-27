using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class MyRequestsPage : ContentPage
{
    readonly MyRequestsViewModel _vm;

    public MyRequestsPage(MyRequestsViewModel viewModel)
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
