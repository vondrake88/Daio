using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class GalleryManagementPage : ContentPage
{
    readonly GalleryManagementViewModel _vm;

    public GalleryManagementPage(GalleryManagementViewModel viewModel)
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
