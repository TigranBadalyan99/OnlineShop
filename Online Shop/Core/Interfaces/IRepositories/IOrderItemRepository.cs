using Core.Models;

namespace Core.Interfaces.IRepositories;

public interface IOrderItemRepository : IRepository<OrderItem>
{
    Task<IEnumerable<OrderItem>> GetItemsByOrderIdAsync(int orderId);
}
