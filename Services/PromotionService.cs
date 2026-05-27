using Daio.Models;

namespace Daio.Services;

public class PromotionService : IPromotionService
{
    private readonly ApiClient _api;

    public PromotionService(ApiClient apiClient) => _api = apiClient;

    public async Task<List<Promotion>> GetActivePromotionsAsync()
    {
        var dtos = await _api.GetAsync<List<ApiPromotionDto>>("api/promotions");
        if (dtos == null) return new List<Promotion>();
        return dtos.Select(MapPromotion).ToList();
    }

    public async Task<List<Promotion>> GetAllPromotionsAsync()
    {
        var dtos = await _api.GetAsync<List<ApiPromotionDto>>("api/promotions/all");
        if (dtos == null) return new List<Promotion>();
        return dtos.Select(MapPromotion).ToList();
    }

    public async Task<bool> CreatePromotionAsync(Promotion promo)
    {
        return await _api.PostNoContentAsync("api/promotions", new
        {
            promo.Title,
            promo.Description,
            promo.ImageUrl,
            promo.DiscountPercent,
            promo.ValidFrom,
            promo.ValidTo,
            promo.IsActive
        });
    }

    public async Task<bool> UpdatePromotionAsync(Promotion promo)
    {
        var result = await _api.PutAsync<ApiPromotionDto>($"api/promotions/{promo.Id}", new
        {
            promo.Title,
            promo.Description,
            promo.ImageUrl,
            promo.DiscountPercent,
            promo.ValidFrom,
            promo.ValidTo,
            promo.IsActive
        });
        return result != null;
    }

    public async Task<bool> DeletePromotionAsync(string promoId)
    {
        return await _api.DeleteAsync($"api/promotions/{promoId}");
    }

    private static Promotion MapPromotion(ApiPromotionDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Description = dto.Description ?? "",
        ImageUrl = dto.ImageUrl ?? "",
        DiscountPercent = dto.DiscountPercent,
        ValidFrom = dto.ValidFrom,
        ValidTo = dto.ValidTo,
        IsActive = dto.IsActive,
    };
}
