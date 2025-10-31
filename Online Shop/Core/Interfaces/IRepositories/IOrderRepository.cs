using Core.Models;

namespace Core.Interfaces.IRepositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetOrderByUserIdAsync(int userId);
    Task<Order?> GetOrderWithItemsAsync(int orderid);
}