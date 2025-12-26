namespace InventoryManagement.Wpf.Models;

public sealed class Item
{
    public int ItemId { get; set; }
    public string Name { get; set; } = "";
    public string? SKU { get; set; }
    public int MinStock { get; set; }
    public decimal? Price { get; set; }
    public DateTime LastUpdatedUtc { get; set; }
}
