namespace Daio.Models;

public class Category
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string IconName { get; set; } = "";
    public List<Product> Products { get; set; } = new();
    public Color CardColor { get; set; } = Color.FromArgb("#1A3A5C");
    public string Subtitle { get; set; } = "";
}
