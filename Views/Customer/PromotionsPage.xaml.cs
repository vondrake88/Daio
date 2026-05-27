using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class PromotionsPage : ContentPage
{
    readonly PromotionsViewModel _vm;

    public PromotionsPage(PromotionsViewModel viewModel)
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
