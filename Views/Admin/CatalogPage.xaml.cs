using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class CatalogPage : ContentPage
{
    readonly CatalogViewModel _vm;

    public CatalogPage(CatalogViewModel viewModel)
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
