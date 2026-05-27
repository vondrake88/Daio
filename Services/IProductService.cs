using Daio.Models;

namespace Daio.Services;

public interface IProductService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Product>> GetProductsByCategoryAsync(string categoryId);
    Task<List<Product>> GetAllProductsAsync();
    Task<Product?> GetProductAsync(string productId);
    Task<List<Product>> GetFavoritesAsync();
    Task AddFavoriteAsync(string productId);
    Task RemoveFavoriteAsync(string productId);
}
