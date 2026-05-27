using Daio.Models;

namespace Daio.Services;

public interface IGalleryService
{
    Task<List<GalleryPhoto>> GetPhotosAsync();
    Task<bool> AddPhotoAsync(string title, string? imageUrl, string? category);
    Task<bool> DeletePhotoAsync(string photoId);
}
