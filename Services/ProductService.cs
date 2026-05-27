using Daio.Data;
using Daio.Models;

namespace Daio.Services;

public class ProductService : IProductService
{
    private readonly ApiClient _api;

    public ProductService(ApiClient apiClient) => _api = apiClient;

    // ── Categories ────────────────────────────────────────────────────────────
    // Returns local Bilka categories first, then any extra categories from API
    // that are not already covered locally (matched by name).
    public async Task<List<Category>> GetCategoriesAsync()
    {
        var local = BilkaCatalogData.GetCategories();
        var localNames = local.Select(c => c.Name.ToLowerInvariant()).ToHashSet();

        try
        {
            var dtos = await _api.GetAsync<List<ApiCategoryDto>>("api/categories");
            if (dtos != null)
            {
                var extra = dtos
                    .Where(d => !localNames.Contains(d.Name.ToLowerInvariant()))
                    .Select(MapCategory);
                local.AddRange(extra);
            }
        }
        catch { /* offline — local data only */ }

        return local;
    }

    // ── Products by category ──────────────────────────────────────────────────
    // Returns local products for known Bilka category IDs, merging API prices
    // where available. For API-only categories, falls back to API data alone.
    public async Task<List<Product>> GetProductsByCategoryAsync(string categoryId)
    {
        var local = BilkaCatalogData.GetProductsByCategory(categoryId);

        try
        {
            var dtos = await _api.GetAsync<List<ApiProductDto>>($"api/products?categoryId={categoryId}");
            if (dtos != null && dtos.Count > 0)
            {
                // Build a price/availability lookup from the API by product name
                var apiByName = dtos.ToDictionary(
                    d => d.Name.ToLowerInvariant(),
                    d => d,
                    StringComparer.OrdinalIgnoreCase);

                if (local.Count > 0)
                {
                    // Merge: apply API price/availability to matching local products
                    foreach (var p in local)
                    {
                        if (apiByName.TryGetValue(p.Name.ToLowerInvariant(), out var match))
                        {
                            p.Price       = match.Price;
                            p.IsAvailable = match.IsAvailable;
                            p.ImageUrl    = match.ImageUrl ?? p.ImageUrl;
                        }
                    }
                    // Append API products whose names aren't in local catalog
                    var localNames = local.Select(p => p.Name.ToLowerInvariant()).ToHashSet();
                    local.AddRange(dtos
                        .Where(d => !localNames.Contains(d.Name.ToLowerInvariant()))
                        .Select(MapProduct));
                }
                else
                {
                    // API-only category — use API data directly
                    return dtos.Select(MapProduct).ToList();
                }
            }
        }
        catch { /* offline — local data only */ }

        return local;
    }

    // ── Other API methods (unchanged) ─────────────────────────────────────────
    public async Task<List<Product>> GetAllProductsAsync()
    {
        try
        {
            var dtos = await _api.GetAsync<List<ApiProductDto>>("api/products");
            if (dtos != null) return dtos.Select(MapProduct).ToList();
        }
        catch { }
        return new List<Product>();
    }

    public async Task<Product?> GetProductAsync(string productId)
    {
        try
        {
            var dto = await _api.GetAsync<ApiProductDto>($"api/products/{productId}");
            if (dto != null) return MapProduct(dto);
        }
        catch { }
        // Fall back to local catalog
        return BilkaCatalogData.GetProductsByCategory(BilkaCatalogData.IdSistemeAcoperis)
            .Concat(BilkaCatalogData.GetProductsByCategory(BilkaCatalogData.IdSipcaGard))
            .Concat(BilkaCatalogData.GetProductsByCategory(BilkaCatalogData.IdFolii))
            .FirstOrDefault(p => p.Id == productId);
    }

    public async Task<List<Product>> GetFavoritesAsync()
    {
        try
        {
            var dtos = await _api.GetAsync<List<ApiProductDto>>("api/products/favorites");
            if (dtos != null) return dtos.Select(MapProduct).ToList();
        }
        catch { }
        return new List<Product>();
    }

    public async Task AddFavoriteAsync(string productId)    =>
        await _api.PostNoContentAsync($"api/products/{productId}/favorite");

    public async Task RemoveFavoriteAsync(string productId) =>
        await _api.DeleteAsync($"api/products/{productId}/favorite");

    // ── Mappers ───────────────────────────────────────────────────────────────
    private static Category MapCategory(ApiCategoryDto dto)
    {
        var name = dto.Name;
        (string icon, string color, string subtitle) = name switch
        {
            var n when n.Contains("Sisteme", StringComparison.OrdinalIgnoreCase) ||
                       n.Contains("Acoperiș", StringComparison.OrdinalIgnoreCase)
                => ("🏠", "#B71C1C", "Țiglă metalică, sistem pluvial și accesorii"),
            var n when n.Contains("Țiglă",  StringComparison.OrdinalIgnoreCase) ||
                       n.Contains("Tigla",   StringComparison.OrdinalIgnoreCase)
                => ("🏠", "#B71C1C", "Modele tip țiglă și Retro Panel"),
            var n when n.Contains("Tablă",  StringComparison.OrdinalIgnoreCase) ||
                       n.Contains("Tabla",   StringComparison.OrdinalIgnoreCase)
                => ("📐", "#1A3A5C", "Tablă cutată, fluită și sinus"),
            var n when n.Contains("Pluvial", StringComparison.OrdinalIgnoreCase)
                => ("🌧️", "#0D47A1", "Jgheaburi, burlane și accesorii"),
            var n when n.Contains("Accesorii", StringComparison.OrdinalIgnoreCase)
                => ("🔧", "#4A148C", "Coame, dolii, opritori, benzi"),
            var n when n.Contains("Gard", StringComparison.OrdinalIgnoreCase)
                => ("🧱", "#1B5E20", "Modele Berna, Sofia, Haga, Oslo"),
            var n when n.Contains("Folie",   StringComparison.OrdinalIgnoreCase) ||
                       n.Contains("Folii",   StringComparison.OrdinalIgnoreCase) ||
                       n.Contains("Membrane",StringComparison.OrdinalIgnoreCase)
                => ("🌿", "#004D40", "Folie difuzie și termoreflexivă"),
            _ => (ResolveIcon(dto.IconName), "#37474F", ""),
        };
        return new Category
        {
            Id          = dto.Id,
            Name        = dto.Name,
            Description = dto.Description ?? "",
            IconName    = icon,
            CardColor   = Color.FromArgb(color),
            Subtitle    = subtitle,
        };
    }

    private static string ResolveIcon(string? apiIconName) => apiIconName?.ToLowerInvariant() switch
    {
        "shutter"  => "🪟", "garage"  => "🏠", "chimney" => "🔥",
        "window"   => "🪟", "roof"    => "🏗️", "skylight" => "🏡",
        "solar"    => "☀️", "catalog" => "📦", "door"    => "🚪",
        _          => "📦",
    };

    private static Product MapProduct(ApiProductDto dto) => new()
    {
        Id          = dto.Id,
        CategoryId  = dto.CategoryId,
        Name        = dto.Name,
        Description = dto.Description ?? "",
        Price       = dto.Price,
        Unit        = dto.Unit,
        ImageUrl    = dto.ImageUrl ?? "",
        IsAvailable = dto.IsAvailable,
        IsFavorite  = dto.IsFavorite,
        Subcategory = dto.Subcategory ?? InferSubcategory(dto.Name),
    };

    private static string InferSubcategory(string name)
    {
        if (name.Contains("Retro", StringComparison.OrdinalIgnoreCase))     return "Retro Panel";
        if (name.Contains("Fluită", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Fluita", StringComparison.OrdinalIgnoreCase))    return "Tablă Fluită";
        if (name.Length >= 2 && name[0] == 'T' && char.IsDigit(name[1]))   return "Tablă Cutată";
        if (name.Contains("S18",   StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Sinus", StringComparison.OrdinalIgnoreCase))     return "Tablă Cutată";
        if (name.Contains("Jgheab", StringComparison.OrdinalIgnoreCase))    return "Jgheaburi & Burlane";
        if (name.Contains("Burlan", StringComparison.OrdinalIgnoreCase))    return "Jgheaburi & Burlane";
        if (name.Contains("ALU",    StringComparison.Ordinal))              return "Folie Termoreflexivă";
        if (name.Contains("Folie",  StringComparison.OrdinalIgnoreCase))    return "Folie Difuzie";
        return "";
    }
}
