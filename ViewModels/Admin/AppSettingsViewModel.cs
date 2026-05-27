using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class AppSettingsViewModel : BaseViewModel
{
    readonly IAuthService _auth;

    string _companyName = string.Empty;
    string _contactPhone = string.Empty;
    string _contactEmail = string.Empty;
    bool _enableNotifications;
    bool _enableGuestAccess;
    bool _maintenanceMode;

    public string CompanyName { get => _companyName; set { _companyName = value; OnPropertyChanged(); } }
    public string ContactPhone { get => _contactPhone; set { _contactPhone = value; OnPropertyChanged(); } }
    public string ContactEmail { get => _contactEmail; set { _contactEmail = value; OnPropertyChanged(); } }
    public bool EnableNotifications { get => _enableNotifications; set { _enableNotifications = value; OnPropertyChanged(); } }
    public bool EnableGuestAccess { get => _enableGuestAccess; set { _enableGuestAccess = value; OnPropertyChanged(); } }
    public bool MaintenanceMode { get => _maintenanceMode; set { _maintenanceMode = value; OnPropertyChanged(); } }
    public string AppVersion { get; } = "1.0.0";

    bool _isDarkTheme;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (_isDarkTheme == value) return;
            _isDarkTheme = value;
            OnPropertyChanged();
            Application.Current!.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
            Preferences.Default.Set("dark_theme", value);
        }
    }

    public void SyncTheme()
    {
        _isDarkTheme = Preferences.Default.Get("dark_theme", false);
        OnPropertyChanged(nameof(IsDarkTheme));
    }

    public ICommand SaveCommand { get; }
    public ICommand LogoutCommand { get; }

    public AppSettingsViewModel(IAuthService authService)
    {
        Title = "Setări Aplicație";
        _auth = authService;

        _companyName         = Preferences.Default.Get("company_name",          "Daio Construct SRL");
        _contactPhone        = Preferences.Default.Get("contact_phone",          "+40 264 123 456");
        _contactEmail        = Preferences.Default.Get("contact_email",          "contact@daio.ro");
        _enableNotifications = Preferences.Default.Get("enable_notifications",   true);
        _enableGuestAccess   = Preferences.Default.Get("enable_guest_access",    true);
        _maintenanceMode     = Preferences.Default.Get("maintenance_mode",       false);
        _isDarkTheme         = Preferences.Default.Get("dark_theme",             false);

        SaveCommand = new Command(async () =>
        {
            Preferences.Default.Set("company_name",        _companyName);
            Preferences.Default.Set("contact_phone",       _contactPhone);
            Preferences.Default.Set("contact_email",       _contactEmail);
            Preferences.Default.Set("enable_notifications",_enableNotifications);
            Preferences.Default.Set("enable_guest_access", _enableGuestAccess);
            Preferences.Default.Set("maintenance_mode",    _maintenanceMode);
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Salvat", "Setările au fost salvate.", "OK");
        });

        LogoutCommand = new Command(() =>
        {
            _auth.LogoutAsync();
            var customerShell = IPlatformApplication.Current!.Services.GetRequiredService<CustomerShell>();
            Application.Current!.Windows[0].Page = customerShell;
        });
    }
}
