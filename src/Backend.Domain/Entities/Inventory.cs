namespace Backend.Domain.Entities;

public class Inventory : BaseEntity
{
    public string ProductName { get; set; } = string.Empty;
    public string? ProductDescription { get; set; }
    public string? SKU { get; set; }
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; } = true;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
