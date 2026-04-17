using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Domain.Interfaces;

namespace Backend.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IRepository<Inventory> _inventoryRepository;

    public OrderService(IOrderRepository orderRepository, IRepository<Inventory> inventoryRepository)
    {
        _orderRepository = orderRepository;
        _inventoryRepository = inventoryRepository;
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync()
    {
        var orders = await _orderRepository.GetAllWithItemsAsync();
        return orders.Select(MapToDto);
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(id);
        return order == null ? null : MapToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetByCustomerIdAsync(int customerId)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
        return orders.Select(MapToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetByFromDateAndToDateAsync(DateTime FromDate, DateTime ToDate)
    {
        if (FromDate > ToDate)
            throw new ArgumentException("FromDate must be before or equal to ToDate.");

        // Set time bounds for accurate date range filtering
        var startDate = DateTime.SpecifyKind(FromDate.Date, DateTimeKind.Utc);
        var endDate = DateTime.SpecifyKind(ToDate.Date.AddDays(1), DateTimeKind.Utc);

        var orders = await _orderRepository.GetAllWithItemsAsync();
        return orders
            .Where(o => o.OrderDate >= startDate && o.OrderDate < endDate)
            .Select(MapToDto);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            OrderDate = DateTime.SpecifyKind(dto.OrderDate, DateTimeKind.Utc),
            OrderNumber = GenerateOrderNumber(),
            Status = "Pending",
            ShippingAddress = dto.ShippingAddress,
            ShippingCity = dto.ShippingCity,
            ShippingState = dto.ShippingState,
            ShippingZipCode = dto.ShippingZipCode,
            ShippingCountry = dto.ShippingCountry,
            Notes = dto.Notes,
        };

        foreach (var itemDto in dto.OrderItems)
        {
            var inventory = await _inventoryRepository.GetByIdAsync(itemDto.InventoryId)
                ?? throw new KeyNotFoundException($"Inventory item with ID {itemDto.InventoryId} not found.");

            order.OrderItems.Add(new OrderItem
            {
                InventoryId = itemDto.InventoryId,
                Quantity = itemDto.Quantity,
                UnitPrice = inventory.UnitPrice,
                TotalPrice = inventory.UnitPrice * itemDto.Quantity,
            });
        }

        order.TotalAmount = order.OrderItems.Sum(oi => oi.TotalPrice);

        var created = await _orderRepository.AddAsync(order);
        var result = await _orderRepository.GetByIdWithItemsAsync(created.Id);
        return MapToDto(result!);
    }

    public async Task<OrderDto> UpdateAsync(int id, UpdateOrderDto dto)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(id)
            ?? throw new KeyNotFoundException($"Order with ID {id} not found.");

        if (dto.CustomerId.HasValue) order.CustomerId = dto.CustomerId.Value;
        if (dto.OrderDate.HasValue) order.OrderDate = DateTime.SpecifyKind(dto.OrderDate.Value, DateTimeKind.Utc);
        if (dto.Status != null) order.Status = dto.Status;
        if (dto.ShippingAddress != null) order.ShippingAddress = dto.ShippingAddress;
        if (dto.ShippingCity != null) order.ShippingCity = dto.ShippingCity;
        if (dto.ShippingState != null) order.ShippingState = dto.ShippingState;
        if (dto.ShippingZipCode != null) order.ShippingZipCode = dto.ShippingZipCode;
        if (dto.ShippingCountry != null) order.ShippingCountry = dto.ShippingCountry;
        if (dto.Notes != null) order.Notes = dto.Notes;

        await _orderRepository.UpdateAsync(order);
        var result = await _orderRepository.GetByIdWithItemsAsync(id);
        return MapToDto(result!);
    }

    public async Task DeleteAsync(int id)
    {
        await _orderRepository.DeleteAsync(id);
    }

    public async Task<OrderDto> AddOrderItemAsync(int orderId, AddOrderItemDto dto)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId)
            ?? throw new KeyNotFoundException($"Order with ID {orderId} not found.");

        var inventory = await _inventoryRepository.GetByIdAsync(dto.InventoryId)
            ?? throw new KeyNotFoundException($"Inventory item with ID {dto.InventoryId} not found.");

        order.OrderItems.Add(new OrderItem
        {
            OrderId = orderId,
            InventoryId = dto.InventoryId,
            Quantity = dto.Quantity,
            UnitPrice = inventory.UnitPrice,
            TotalPrice = inventory.UnitPrice * dto.Quantity,
        });

        order.TotalAmount = order.OrderItems.Sum(oi => oi.TotalPrice);
        await _orderRepository.UpdateAsync(order);

        var result = await _orderRepository.GetByIdWithItemsAsync(orderId);
        return MapToDto(result!);
    }

    public async Task<OrderDto> UpdateOrderItemAsync(int orderId, int itemId, UpdateOrderItemDto dto)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId)
            ?? throw new KeyNotFoundException($"Order with ID {orderId} not found.");

        var item = order.OrderItems.FirstOrDefault(oi => oi.Id == itemId)
            ?? throw new KeyNotFoundException($"Order item with ID {itemId} not found in order {orderId}.");

        item.Quantity = dto.Quantity;
        item.TotalPrice = item.UnitPrice * dto.Quantity;
        order.TotalAmount = order.OrderItems.Sum(oi => oi.TotalPrice);

        await _orderRepository.UpdateAsync(order);
        var result = await _orderRepository.GetByIdWithItemsAsync(orderId);
        return MapToDto(result!);
    }

    public async Task<OrderDto> RemoveOrderItemAsync(int orderId, int itemId)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId)
            ?? throw new KeyNotFoundException($"Order with ID {orderId} not found.");

        var item = order.OrderItems.FirstOrDefault(oi => oi.Id == itemId)
            ?? throw new KeyNotFoundException($"Order item with ID {itemId} not found in order {orderId}.");

        order.OrderItems.Remove(item);
        order.TotalAmount = order.OrderItems.Sum(oi => oi.TotalPrice);

        await _orderRepository.UpdateAsync(order);
        var result = await _orderRepository.GetByIdWithItemsAsync(orderId);
        return MapToDto(result!);
    }

    private static string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }

    private static OrderDto MapToDto(Order order) => new()
    {
        Id = order.Id,
        CustomerId = order.CustomerId,
        OrderNumber = order.OrderNumber,
        OrderDate = order.OrderDate,
        Status = order.Status,
        TotalAmount = order.TotalAmount,
        ShippingAddress = order.ShippingAddress,
        ShippingCity = order.ShippingCity,
        ShippingState = order.ShippingState,
        ShippingZipCode = order.ShippingZipCode,
        ShippingCountry = order.ShippingCountry,
        Notes = order.Notes,
        CreatedAt = order.CreatedAt,
        OrderItems = order.OrderItems.Select(MapItemToDto).ToList(),
    };

    private static OrderItemDto MapItemToDto(OrderItem item) => new()
    {
        Id = item.Id,
        InventoryId = item.InventoryId,
        ProductName = item.Inventory?.ProductName ?? string.Empty,
        Quantity = item.Quantity,
        UnitPrice = item.UnitPrice,
        TotalPrice = item.TotalPrice,
    };
}
