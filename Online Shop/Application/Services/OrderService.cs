using Core.Interfaces.IRepositories;
using Core.Interfaces.IServices;
using Core.Models;

namespace Application.Services;

public class OrderService(IOrderRepository orderRepository) : IOrderService
{
    public async Task<IEnumerable<Order>> GetAllAsync() =>
        await orderRepository.GetAllAsync();

    public async Task<Order?> GetByIdAsync(int id) =>
        await orderRepository.GetByIdAsync(id);

    public async Task AddAsync(Order order) =>
        await orderRepository.AddAsync(order);

    public async Task UpdateAsync(Order order) =>
        await orderRepository.UpdateAsync(order);

    public async Task DeleteAsync(int id) =>
        await orderRepository.DeleteAsync(id);


    public async Task<IEnumerable<Order>> GetOrdersWithItemsAsync()
    {
        var allOrders = await orderRepository.GetAllAsync();


        return allOrders.Select(order =>
        {
            order.OrderItems = order.OrderItems ?? new List<OrderItem>();
            foreach (var item in order.OrderItems)
            {
                _ = item.Product;
            }

            return order;
        });
    }
}