using System.Windows.Input;

namespace Daio.ViewModels.Customer;

public class SettingsViewModel : BaseViewModel
{
    bool _isDarkTheme;

    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (_isDarkTheme == value) return;
            _isDarkTheme = value;
            OnPropertyChanged();
            ApplyTheme(value);
        }
    }

    public SettingsViewModel()
    {
        Title = "Setări";
        _isDarkTheme = Preferences.Default.Get("dark_theme", false);
    }

    public void SyncTheme()
    {
        _isDarkTheme = Preferences.Default.Get("dark_theme", false);
        OnPropertyChanged(nameof(IsDarkTheme));
    }

    static void ApplyTheme(bool dark)
    {
        Application.Current!.UserAppTheme = dark ? AppTheme.Dark : AppTheme.Light;
        Preferences.Default.Set("dark_theme", dark);
    }
}
