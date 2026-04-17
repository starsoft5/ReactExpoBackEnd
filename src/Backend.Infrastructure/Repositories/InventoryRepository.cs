using Backend.Domain.Entities;
using Backend.Domain.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class InventoryRepository : Repository<Inventory>, IInventoryRepository
{
    public InventoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Inventory?> GetBySKUAsync(string sku)
    {
        return await _dbSet.FirstOrDefaultAsync(i =>
            i.SKU != null && i.SKU.ToLower() == sku.ToLower());
    }

    public async Task<bool> SKUExistsAsync(string sku)
    {
        return await _dbSet.AnyAsync(i =>
            i.SKU != null && i.SKU.ToLower() == sku.ToLower());
    }
}
