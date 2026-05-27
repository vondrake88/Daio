using System.Security.Claims;
using DaioApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DaioApi.Controllers;

[ApiController]
[Route("api/gallery")]
public class GalleryController : ControllerBase
{
    private readonly AppDbContext _db;

    public GalleryController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GalleryPhotoDto>>> GetAll()
    {
        var photos = await _db.GalleryPhotos
            .OrderByDescending(p => p.UploadedAt)
            .Select(p => new GalleryPhotoDto(p.Id, p.Title, p.ImageUrl, p.Category, p.UploadedAt))
            .ToListAsync();

        return Ok(photos);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    public async Task<ActionResult<GalleryPhotoDto>> Create([FromBody] GalleryCreateRequest request)
    {
        var currentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var photo = new GalleryPhotoEntity
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            ImageUrl = request.ImageUrl,
            Category = request.Category,
            UploadedBy = currentUserId,
            UploadedAt = DateTime.UtcNow
        };

        _db.GalleryPhotos.Add(photo);
        await _db.SaveChangesAsync();

        var dto = new GalleryPhotoDto(photo.Id, photo.Title, photo.ImageUrl, photo.Category, photo.UploadedAt);
        return CreatedAtAction(null, new { id = photo.Id }, dto);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var photo = await _db.GalleryPhotos.FindAsync(id);
        if (photo is null)
            return NotFound(new { message = "Gallery photo not found." });

        _db.GalleryPhotos.Remove(photo);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
