using System.Security.Claims;
using DaioApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DaioApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : null;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(
        [FromQuery] Guid? categoryId,
        [FromQuery] string? search)
    {
        var currentUserId = GetCurrentUserId();

        HashSet<Guid>? favoriteIds = null;
        if (currentUserId.HasValue)
        {
            favoriteIds = (await _db.Favorites
                .Where(f => f.UserId == currentUserId.Value)
                .Select(f => f.ProductId)
                .ToListAsync())
                .ToHashSet();
        }

        var query = _db.Products.AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));

        var products = await query
            .Select(p => new
            {
                p.Id,
                p.CategoryId,
                p.Name,
                p.Description,
                p.Price,
                p.Unit,
                p.ImageUrl,
                p.IsAvailable
            })
            .ToListAsync();

        var result = products.Select(p => new ProductDto(
            p.Id,
            p.CategoryId,
            p.Name,
            p.Description,
            p.Price,
            p.Unit,
            p.ImageUrl,
            p.IsAvailable,
            favoriteIds?.Contains(p.Id) ?? false));

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id)
    {
        var currentUserId = GetCurrentUserId();

        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = "Product not found." });

        bool isFavorite = false;
        if (currentUserId.HasValue)
        {
            isFavorite = await _db.Favorites
                .AnyAsync(f => f.UserId == currentUserId.Value && f.ProductId == id);
        }

        return Ok(new ProductDto(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Description,
            product.Price,
            product.Unit,
            product.ImageUrl,
            product.IsAvailable,
            isFavorite));
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] ProductDto dto)
    {
        var now = DateTime.UtcNow;
        var product = new ProductEntity
        {
            Id = Guid.NewGuid(),
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Unit = dto.Unit,
            ImageUrl = dto.ImageUrl,
            IsAvailable = dto.IsAvailable,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id },
            new ProductDto(product.Id, product.CategoryId, product.Name, product.Description,
                product.Price, product.Unit, product.ImageUrl, product.IsAvailable, false));
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProductDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = "Product not found." });

        product.CategoryId = dto.CategoryId;
        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Unit = dto.Unit;
        product.ImageUrl = dto.ImageUrl;
        product.IsAvailable = dto.IsAvailable;
        product.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = "Product not found." });

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("favorites")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetFavorites()
    {
        var currentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var favoriteProductIds = (await _db.Favorites
            .Where(f => f.UserId == currentUserId)
            .Select(f => f.ProductId)
            .ToListAsync())
            .ToHashSet();

        var products = await _db.Products
            .Where(p => favoriteProductIds.Contains(p.Id))
            .Select(p => new ProductDto(
                p.Id,
                p.CategoryId,
                p.Name,
                p.Description,
                p.Price,
                p.Unit,
                p.ImageUrl,
                p.IsAvailable,
                true))
            .ToListAsync();

        return Ok(products);
    }

    [Authorize]
    [HttpPost("{id:guid}/favorite")]
    public async Task<IActionResult> AddFavorite(Guid id)
    {
        var currentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var productExists = await _db.Products.AnyAsync(p => p.Id == id);
        if (!productExists)
            return NotFound(new { message = "Product not found." });

        var alreadyFavorited = await _db.Favorites
            .AnyAsync(f => f.UserId == currentUserId && f.ProductId == id);

        if (!alreadyFavorited)
        {
            _db.Favorites.Add(new FavoriteEntity
            {
                UserId = currentUserId,
                ProductId = id,
                AddedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
        }

        return Ok(new { message = "Added to favorites." });
    }

    [Authorize]
    [HttpDelete("{id:guid}/favorite")]
    public async Task<IActionResult> RemoveFavorite(Guid id)
    {
        var currentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var favorite = await _db.Favorites
            .FirstOrDefaultAsync(f => f.UserId == currentUserId && f.ProductId == id);

        if (favorite is not null)
        {
            _db.Favorites.Remove(favorite);
            await _db.SaveChangesAsync();
        }

        return Ok(new { message = "Removed from favorites." });
    }
}
