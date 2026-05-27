using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class SettingsPage : ContentPage
{
    readonly SettingsViewModel _vm;

    public SettingsPage() : this(
        IPlatformApplication.Current!.Services.GetRequiredService<SettingsViewModel>()) { }

    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.SyncTheme();
    }
}
