using Daio.Models;

namespace Daio.Services;

public interface IPromotionService
{
    Task<List<Promotion>> GetActivePromotionsAsync();
    Task<List<Promotion>> GetAllPromotionsAsync();
    Task<bool> CreatePromotionAsync(Promotion promo);
    Task<bool> UpdatePromotionAsync(Promotion promo);
    Task<bool> DeletePromotionAsync(string promoId);
}
