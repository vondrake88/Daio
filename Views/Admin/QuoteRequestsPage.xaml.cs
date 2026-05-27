using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class QuoteRequestsPage : ContentPage
{
    readonly QuoteRequestsViewModel _vm;

    public QuoteRequestsPage(QuoteRequestsViewModel viewModel)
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
