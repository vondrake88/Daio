using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

[QueryProperty(nameof(PromoId), "PromoId")]
public class PromoEditViewModel : BaseViewModel
{
    readonly INavigationService _nav;

    string _promoId = "";
    string _promoTitle = "";
    string _description = "";
    decimal _discountPercent;
    DateTime _validFrom = DateTime.Now;
    DateTime _validTo = DateTime.Now.AddDays(30);
    bool _isActive = true;

    public string PromoId { get => _promoId; set { _promoId = value; OnPropertyChanged(); LoadPromo(); } }
    public string PromoTitle { get => _promoTitle; set { _promoTitle = value; OnPropertyChanged(); } }
    public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }
    public decimal DiscountPercent { get => _discountPercent; set { _discountPercent = value; OnPropertyChanged(); } }
    public DateTime ValidFrom { get => _validFrom; set { _validFrom = value; OnPropertyChanged(); } }
    public DateTime ValidTo { get => _validTo; set { _validTo = value; OnPropertyChanged(); } }
    public bool IsActive { get => _isActive; set { _isActive = value; OnPropertyChanged(); } }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public PromoEditViewModel(INavigationService navigationService)
    {
        _nav = navigationService;
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await _nav.GoBackAsync());
    }

    void LoadPromo()
    {
        if (_promoId == "new")
        {
            Title = "Promoție Nouă";
            return;
        }
        Title = "Editare Promoție";
        PromoTitle = "Reducere Ciment 20%";
        Description = "Ciment Portland CEM I la preț redus.";
        DiscountPercent = 20;
        ValidFrom = DateTime.Now.AddDays(-5);
        ValidTo = DateTime.Now.AddDays(25);
        IsActive = true;
    }

    async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(PromoTitle))
        {
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Titlul promoției este obligatoriu.", "OK");
            return;
        }
        IsBusy = true;
        try
        {
            await Task.Delay(400);
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Salvat", "Promoția a fost salvată.", "OK");
            await _nav.GoBackAsync();
        }
        finally { IsBusy = false; }
    }
}
