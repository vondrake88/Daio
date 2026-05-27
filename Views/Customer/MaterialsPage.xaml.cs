using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class MaterialsPage : ContentPage
{
    readonly MaterialsViewModel _vm;

    public MaterialsPage(MaterialsViewModel viewModel)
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
