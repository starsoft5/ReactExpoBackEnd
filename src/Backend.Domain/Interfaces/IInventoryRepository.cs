using Backend.Domain.Entities;

namespace Backend.Domain.Interfaces;

public interface IInventoryRepository : IRepository<Inventory>
{
    Task<Inventory?> GetBySKUAsync(string sku);
    Task<bool> SKUExistsAsync(string sku);
}
