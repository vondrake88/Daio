using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class AppSettingsPage : ContentPage
{
    readonly AppSettingsViewModel _vm;

    public AppSettingsPage() : this(
        IPlatformApplication.Current!.Services.GetRequiredService<AppSettingsViewModel>()) { }

    public AppSettingsPage(AppSettingsViewModel viewModel)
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
