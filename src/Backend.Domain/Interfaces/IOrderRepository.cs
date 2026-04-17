using Backend.Domain.Entities;

namespace Backend.Domain.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByIdWithItemsAsync(int id);
    Task<IEnumerable<Order>> GetAllWithItemsAsync();
    Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
}
