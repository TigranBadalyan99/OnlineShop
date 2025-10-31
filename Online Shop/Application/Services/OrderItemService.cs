using Core.Interfaces.IRepositories;
using Core.Interfaces.IServices;
using Core.Models;

namespace Application.Services;

public class OrderItemService : IOrderItemService
{
    private readonly IOrderItemRepository _orderItemRepository;

    public OrderItemService(IOrderItemRepository orderItemRepository)
    {
        _orderItemRepository = orderItemRepository;
    }

    public async Task<IEnumerable<OrderItem>> GetAllAsync() =>
        await _orderItemRepository.GetAllAsync();

    public async Task<OrderItem?> GetByIdAsync(int id) =>
        await _orderItemRepository.GetByIdAsync(id);

    public async Task AddAsync(OrderItem orderItem) =>
        await _orderItemRepository.AddAsync(orderItem);

    public async Task UpdateAsync(OrderItem orderItem) =>
        await _orderItemRepository.UpdateAsync(orderItem);

    public async Task DeleteAsync(int id) =>
        await _orderItemRepository.DeleteAsync(id);
}