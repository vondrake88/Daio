using DaioApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DaioApi.Controllers;

[ApiController]
[Route("api/promotions")]
public class PromotionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public PromotionsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PromotionDto>>> GetActive()
    {
        var now = DateTime.UtcNow;
        var promotions = await _db.Promotions
            .Where(p => p.IsActive && p.ValidTo >= now)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(promotions);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<PromotionDto>>> GetAll()
    {
        var promotions = await _db.Promotions
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(promotions);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<PromotionDto>> Create([FromBody] PromotionSaveRequest request)
    {
        var now = DateTime.UtcNow;
        var promotion = new PromotionEntity
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            DiscountPercent = request.DiscountPercent,
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo,
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Promotions.Add(promotion);
        await _db.SaveChangesAsync();

        var dto = MapToDto(promotion);
        return CreatedAtAction(null, new { id = promotion.Id }, dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PromotionSaveRequest request)
    {
        var promotion = await _db.Promotions.FindAsync(id);
        if (promotion is null)
            return NotFound(new { message = "Promotion not found." });

        promotion.Title = request.Title;
        promotion.Description = request.Description;
        promotion.ImageUrl = request.ImageUrl;
        promotion.DiscountPercent = request.DiscountPercent;
        promotion.ValidFrom = request.ValidFrom;
        promotion.ValidTo = request.ValidTo;
        promotion.IsActive = request.IsActive;
        promotion.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(MapToDto(promotion));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var promotion = await _db.Promotions.FindAsync(id);
        if (promotion is null)
            return NotFound(new { message = "Promotion not found." });

        _db.Promotions.Remove(promotion);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static PromotionDto MapToDto(PromotionEntity p) =>
        new(p.Id, p.Title, p.Description, p.ImageUrl, p.DiscountPercent, p.ValidFrom, p.ValidTo, p.IsActive);
}
