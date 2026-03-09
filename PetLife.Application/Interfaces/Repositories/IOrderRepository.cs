using PetLife.Domain.Entities;
using PetLife.Domain.Enums;

namespace PetLife.Application.Interfaces.Repositories;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersByUserAsync(Guid userId);
    Task<IEnumerable<Order>> GetOrdersByShopAsync(Guid shopOwnerId);
    Task<Order?> GetOrderWithDetailsAsync(Guid orderId);
    Task<IEnumerable<Order>> GetOrdersByStatusAsync(OrderStatus status);
}
