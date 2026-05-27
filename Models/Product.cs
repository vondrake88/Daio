namespace Daio.Models;

public class Product
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string Unit { get; set; } = "";
    public string CategoryId { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public bool IsAvailable { get; set; } = true;
    public bool IsFavorite { get; set; }
    public string Subcategory { get; set; } = "";
}
