using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

[QueryProperty(nameof(PromotionId), "PromotionId")]
public class PromotionDetailViewModel : BaseViewModel
{
    readonly INavigationService _nav;

    string _promotionId = "";
    Promotion? _promotion;

    public string PromotionId
    {
        get => _promotionId;
        set { _promotionId = value; OnPropertyChanged(); LoadPromotion(); }
    }

    public Promotion? Promotion
    {
        get => _promotion;
        set { _promotion = value; OnPropertyChanged(); }
    }

    public ICommand GoBackCommand { get; }

    public PromotionDetailViewModel(INavigationService navigationService)
    {
        Title = "Detalii Promoție";
        _nav = navigationService;
        GoBackCommand = new Command(async () => await _nav.GoBackAsync());
    }

    void LoadPromotion()
    {
        // In a real app, this would come from a service/repository
        var mockPromotions = new List<Promotion>
        {
            new() { Id = "promo1", Title = "Reducere Ciment 20%", Description = "Ciment Portland CEM I la preț redus pentru comenzi de minimum 10 saci.", DiscountPercent = 20, ValidFrom = DateTime.Now.AddDays(-5), ValidTo = DateTime.Now.AddDays(25), IsActive = true },
            new() { Id = "promo2", Title = "Pachete Finisaje Interior", Description = "Vopsea lavabilă + grund la prețuri speciale pentru renovare completă apartament.", DiscountPercent = 15, ValidFrom = DateTime.Now.AddDays(-2), ValidTo = DateTime.Now.AddDays(30), IsActive = true },
            new() { Id = "promo3", Title = "Fier-Beton Primăvara", Description = "Armătură OB și PC la prețuri reduse. Stoc limitat, ofertă sezonieră.", DiscountPercent = 10, ValidFrom = DateTime.Now.AddDays(-1), ValidTo = DateTime.Now.AddDays(14), IsActive = true },
        };
        Promotion = mockPromotions.FirstOrDefault(p => p.Id == _promotionId)
            ?? new Promotion { Title = "Promoție necunoscută" };
        Title = Promotion.Title;
    }
}
