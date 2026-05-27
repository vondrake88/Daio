using Daio.Models;
using Daio.Services;

namespace Daio.Views;

public partial class SplashPage : ContentPage
{
    readonly IAuthService _authService;

    public SplashPage(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = RunStartupAsync();
    }

    async Task RunStartupAsync()
    {
        try
        {
            await Task.Delay(2000);
            await _authService.TryRestoreSessionAsync();

            var role = _authService.CurrentRole;
            if (role == UserRole.Admin || role == UserRole.Staff)
            {
                var adminShell = IPlatformApplication.Current!.Services
                    .GetRequiredService<AdminShell>();
                Application.Current!.Windows[0].Page = adminShell;
            }
            else
            {
                var customerShell = IPlatformApplication.Current!.Services
                    .GetRequiredService<CustomerShell>();
                Application.Current!.Windows[0].Page = customerShell;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[DAIO FATAL] SplashPage: {ex}");
            await DisplayAlertAsync("Startup Error", ex.ToString(), "OK");
        }
    }
}
