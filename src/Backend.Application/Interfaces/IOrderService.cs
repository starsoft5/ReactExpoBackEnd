using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllAsync();
    Task<OrderDto?> GetByIdAsync(int id);
    Task<IEnumerable<OrderDto>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<OrderDto>> GetByFromDateAndToDateAsync(DateTime FromDate, DateTime ToDate);
    Task<OrderDto> CreateAsync(CreateOrderDto dto);
    Task<OrderDto> UpdateAsync(int id, UpdateOrderDto dto);
    Task DeleteAsync(int id);
    Task<OrderDto> AddOrderItemAsync(int orderId, AddOrderItemDto dto);
    Task<OrderDto> UpdateOrderItemAsync(int orderId, int itemId, UpdateOrderItemDto dto);
    Task<OrderDto> RemoveOrderItemAsync(int orderId, int itemId);
}
