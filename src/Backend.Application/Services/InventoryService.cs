using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Domain.Interfaces;

namespace Backend.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<IEnumerable<InventoryDto>> GetAllAsync()
    {
        var items = await _inventoryRepository.GetAllAsync();
        return items.Select(MapToDto);
    }

    public async Task<InventoryDto?> GetByIdAsync(int id)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        return item == null ? null : MapToDto(item);
    }

    public async Task<InventoryDto> CreateAsync(CreateInventoryDto dto)
    {
        if (dto.SKU != null && await _inventoryRepository.SKUExistsAsync(dto.SKU))
            throw new InvalidOperationException("An inventory item with this SKU already exists.");

        var item = new Inventory
        {
            ProductName = dto.ProductName,
            ProductDescription = dto.ProductDescription,
            SKU = dto.SKU,
            StockQuantity = dto.StockQuantity,
            UnitPrice = dto.UnitPrice,
            IsAvailable = true,
        };

        var created = await _inventoryRepository.AddAsync(item);
        return MapToDto(created);
    }

    public async Task<InventoryDto> UpdateAsync(int id, UpdateInventoryDto dto)
    {
        var item = await _inventoryRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Inventory item with ID {id} not found.");

        item.ProductName = dto.ProductName;
        item.ProductDescription = dto.ProductDescription;
        item.SKU = dto.SKU;
        item.StockQuantity = dto.StockQuantity;
        item.UnitPrice = dto.UnitPrice;
        item.IsAvailable = dto.IsAvailable;

        var updated = await _inventoryRepository.UpdateAsync(item);
        return MapToDto(updated);
    }

    public async Task DeleteAsync(int id)
    {
        await _inventoryRepository.DeleteAsync(id);
    }

    private static InventoryDto MapToDto(Inventory item) => new()
    {
        Id = item.Id,
        ProductName = item.ProductName,
        ProductDescription = item.ProductDescription,
        SKU = item.SKU,
        StockQuantity = item.StockQuantity,
        UnitPrice = item.UnitPrice,
        IsAvailable = item.IsAvailable,
        CreatedAt = item.CreatedAt,
    };
}
