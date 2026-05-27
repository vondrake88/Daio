namespace Daio.Models;

public class GalleryPhoto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Category { get; set; } = "";
    public DateTime UploadedAt { get; set; } = DateTime.Now;
}
