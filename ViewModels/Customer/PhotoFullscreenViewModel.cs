using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

[QueryProperty(nameof(PhotoId), "PhotoId")]
public class PhotoFullscreenViewModel : BaseViewModel
{
    readonly INavigationService _nav;

    string _photoId = "";
    GalleryPhoto? _photo;

    public string PhotoId
    {
        get => _photoId;
        set { _photoId = value; OnPropertyChanged(); LoadPhoto(); }
    }

    public GalleryPhoto? Photo
    {
        get => _photo;
        set { _photo = value; OnPropertyChanged(); }
    }

    public ICommand CloseCommand { get; }

    public PhotoFullscreenViewModel(INavigationService navigationService)
    {
        Title = "Foto";
        _nav = navigationService;
        CloseCommand = new Command(async () => await _nav.GoBackAsync());
    }

    void LoadPhoto()
    {
        Photo = new GalleryPhoto { Id = _photoId, Title = "Fotografie proiect", Category = "General" };
    }
}
