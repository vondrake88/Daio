using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Daio.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    bool _isBusy;
    string _title = "";

    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsNotBusy)); }
    }

    public bool IsNotBusy => !IsBusy;

    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = "") =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
