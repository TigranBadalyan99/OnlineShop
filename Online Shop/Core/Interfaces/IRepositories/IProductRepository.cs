using Core.Models;

namespace Core.Interfaces.IRepositories;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<IEnumerable<Product>> SearchProductsByNameAsync(string name);
}