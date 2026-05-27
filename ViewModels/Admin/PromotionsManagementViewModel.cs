using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class PromotionsManagementViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IPromotionService _promotions;

    public ObservableCollection<Promotion> Promotions { get; } = new();

    public ICommand AddPromoCommand { get; }
    public ICommand EditPromoCommand { get; }
    public ICommand DeletePromoCommand { get; }
    public ICommand ToggleActiveCommand { get; }
    public ICommand RefreshCommand { get; }

    public PromotionsManagementViewModel(INavigationService navigationService, IPromotionService promotionService)
    {
        Title = "Gestionare Promoții";
        _nav = navigationService;
        _promotions = promotionService;

        AddPromoCommand = new Command(async () =>
            await _nav.NavigateToAsync("admin/promoedit",
                new Dictionary<string, object> { ["PromoId"] = "new" }));

        EditPromoCommand = new Command<Promotion>(async p =>
            await _nav.NavigateToAsync("admin/promoedit",
                new Dictionary<string, object> { ["PromoId"] = p.Id }));

        DeletePromoCommand = new Command<Promotion>(async p =>
        {
            var confirmed = await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                "Confirmare", $"Ștergeți promoția '{p.Title}'?", "Da", "Nu");
            if (confirmed)
            {
                var success = await _promotions.DeletePromotionAsync(p.Id);
                if (success)
                    Promotions.Remove(p);
            }
        });

        ToggleActiveCommand = new Command<Promotion>(async p =>
        {
            p.IsActive = !p.IsActive;
            var success = await _promotions.UpdatePromotionAsync(p);
            if (!success)
            {
                // Revert on failure
                p.IsActive = !p.IsActive;
            }
            var idx = Promotions.IndexOf(p);
            Promotions.Remove(p);
            Promotions.Insert(idx, p);
        });

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _promotions.GetAllPromotionsAsync();
            Promotions.Clear();
            foreach (var p in result)
                Promotions.Add(p);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
