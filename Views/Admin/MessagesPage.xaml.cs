using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class MessagesPage : ContentPage
{
    readonly MessagesViewModel _vm;

    public MessagesPage(MessagesViewModel viewModel)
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
