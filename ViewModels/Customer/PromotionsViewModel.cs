using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class PromotionsViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IPromotionService _promotions;

    public ObservableCollection<Promotion> Promotions { get; } = new();

    public ICommand PromotionSelectedCommand { get; }
    public ICommand RefreshCommand { get; }

    public PromotionsViewModel(INavigationService navigationService, IPromotionService promotionService)
    {
        Title = "Promoții";
        _nav = navigationService;
        _promotions = promotionService;

        PromotionSelectedCommand = new Command<Promotion>(async p =>
            await _nav.NavigateToAsync("customer/promotiondetail",
                new Dictionary<string, object> { ["PromotionId"] = p.Id }));

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _promotions.GetActivePromotionsAsync();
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
