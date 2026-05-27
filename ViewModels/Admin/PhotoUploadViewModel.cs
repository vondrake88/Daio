using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class PhotoUploadViewModel : BaseViewModel
{
    readonly INavigationService _nav;

    string _photoTitle = "";
    string _selectedCategory = "";
    string? _selectedImagePath;

    public string PhotoTitle { get => _photoTitle; set { _photoTitle = value; OnPropertyChanged(); } }
    public string SelectedCategory { get => _selectedCategory; set { _selectedCategory = value; OnPropertyChanged(); } }
    public string? SelectedImagePath { get => _selectedImagePath; set { _selectedImagePath = value; OnPropertyChanged(); } }

    public List<string> Categories { get; } = new() { "Rezidențial", "Industrial", "Renovare", "Finisaje", "Infrastructură" };

    public ICommand PickImageCommand { get; }
    public ICommand UploadCommand { get; }
    public ICommand CancelCommand { get; }

    public PhotoUploadViewModel(INavigationService navigationService)
    {
        Title = "Adaugă Fotografie";
        _nav = navigationService;

        PickImageCommand = new Command(async () =>
        {
            var results = await MediaPicker.Default.PickPhotosAsync();
            var result = results?.FirstOrDefault();
            if (result != null)
                SelectedImagePath = result.FullPath;
        });

        UploadCommand = new Command(async () => await UploadAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await _nav.GoBackAsync());
    }

    async Task UploadAsync()
    {
        if (string.IsNullOrWhiteSpace(PhotoTitle))
        {
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Titlul fotografiei este obligatoriu.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            await Task.Delay(800);
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Succes", "Fotografia a fost încărcată.", "OK");
            await _nav.GoBackAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
