using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IInventoryService
{
    Task<IEnumerable<InventoryDto>> GetAllAsync();
    Task<InventoryDto?> GetByIdAsync(int id);
    Task<InventoryDto> CreateAsync(CreateInventoryDto dto);
    Task<InventoryDto> UpdateAsync(int id, UpdateInventoryDto dto);
    Task DeleteAsync(int id);
}
