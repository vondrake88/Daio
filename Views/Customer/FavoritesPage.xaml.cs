using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class FavoritesPage : ContentPage
{
    readonly FavoritesViewModel _vm;

    public FavoritesPage(FavoritesViewModel viewModel)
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
