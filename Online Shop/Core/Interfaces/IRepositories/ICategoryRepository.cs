using Core.Models;

namespace Core.Interfaces.IRepositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetCategoryWithProductsAsync(int CategoryId);
}