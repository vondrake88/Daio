using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class GalleryPage : ContentPage
{
    readonly GalleryViewModel _vm;

    public GalleryPage(GalleryViewModel viewModel)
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
