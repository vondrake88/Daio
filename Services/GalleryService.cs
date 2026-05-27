using Daio.Models;

namespace Daio.Services;

public class GalleryService : IGalleryService
{
    private readonly ApiClient _api;

    public GalleryService(ApiClient apiClient) => _api = apiClient;

    public async Task<List<GalleryPhoto>> GetPhotosAsync()
    {
        var dtos = await _api.GetAsync<List<ApiGalleryPhotoDto>>("api/gallery");
        if (dtos == null) return new List<GalleryPhoto>();
        return dtos.Select(MapPhoto).ToList();
    }

    public async Task<bool> AddPhotoAsync(string title, string? imageUrl, string? category)
    {
        return await _api.PostNoContentAsync("api/gallery", new { title, imageUrl, category });
    }

    public async Task<bool> DeletePhotoAsync(string photoId)
    {
        return await _api.DeleteAsync($"api/gallery/{photoId}");
    }

    private static GalleryPhoto MapPhoto(ApiGalleryPhotoDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        ImageUrl = dto.ImageUrl ?? "",
        Category = dto.Category ?? "",
        UploadedAt = dto.UploadedAt,
    };
}
