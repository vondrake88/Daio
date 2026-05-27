using Daio.Models;
using Daio.Services;

namespace Daio.Views.Admin;

public partial class StaffLoginPage : ContentPage
{
    readonly IAuthService _auth;

    public StaffLoginPage(IAuthService authService)
    {
        InitializeComponent();
        _auth = authService;
    }

    async void OnLoginClicked(object? sender, EventArgs e)
    {
        var email = EmailEntry.Text ?? "";
        var password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync("Eroare", "Completați email-ul și parola.", "OK");
            return;
        }

        var success = await _auth.LoginAsync(email, password);
        if (success && (_auth.CurrentRole == UserRole.Admin || _auth.CurrentRole == UserRole.Staff))
        {
            var shell = IPlatformApplication.Current!.Services.GetRequiredService<AdminShell>();
            Application.Current!.Windows[0].Page = shell;
        }
        else
        {
            // If login succeeded but role is not admin/staff, log back out
            if (success) await _auth.LogoutAsync();
            await DisplayAlertAsync("Acces Refuzat", "Credențialele sunt incorecte sau nu aveți acces.", "OK");
        }
    }
}
