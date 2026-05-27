using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class GalleryManagementViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IGalleryService _gallery;

    public ObservableCollection<GalleryPhoto> Photos { get; } = new();

    public ICommand AddPhotoCommand { get; }
    public ICommand DeletePhotoCommand { get; }
    public ICommand RefreshCommand { get; }

    public GalleryManagementViewModel(INavigationService navigationService, IGalleryService galleryService)
    {
        Title = "Gestionare Galerie";
        _nav = navigationService;
        _gallery = galleryService;

        AddPhotoCommand = new Command(async () =>
            await _nav.NavigateToAsync("admin/photoupload"));

        DeletePhotoCommand = new Command<GalleryPhoto>(async p =>
        {
            var confirmed = await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                "Confirmare", $"Ștergeți fotografia '{p.Title}'?", "Da", "Nu");
            if (confirmed)
            {
                var success = await _gallery.DeletePhotoAsync(p.Id);
                if (success)
                    Photos.Remove(p);
            }
        });

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _gallery.GetPhotosAsync();
            Photos.Clear();
            foreach (var p in result)
                Photos.Add(p);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
