namespace Backend.Application.DTOs;

public class InventoryDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductDescription { get; set; }
    public string? SKU { get; set; }
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateInventoryDto
{
    public string ProductName { get; set; } = string.Empty;
    public string? ProductDescription { get; set; }
    public string? SKU { get; set; }
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class UpdateInventoryDto
{
    public string ProductName { get; set; } = string.Empty;
    public string? ProductDescription { get; set; }
    public string? SKU { get; set; }
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; }
}
