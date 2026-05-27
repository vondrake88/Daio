using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class GalleryViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IGalleryService _gallery;

    public ObservableCollection<GalleryPhoto> Photos { get; } = new();

    public ICommand PhotoSelectedCommand { get; }
    public ICommand RefreshCommand { get; }

    public GalleryViewModel(INavigationService navigationService, IGalleryService galleryService)
    {
        Title = "Galerie";
        _nav = navigationService;
        _gallery = galleryService;

        PhotoSelectedCommand = new Command<GalleryPhoto>(async p =>
            await _nav.NavigateToAsync("customer/photofullscreen",
                new Dictionary<string, object> { ["PhotoId"] = p.Id }));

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
