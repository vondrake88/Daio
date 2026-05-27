using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class PromotionsManagementPage : ContentPage
{
    readonly PromotionsManagementViewModel _vm;

    public PromotionsManagementPage(PromotionsManagementViewModel viewModel)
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
