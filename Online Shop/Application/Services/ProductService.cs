using Core.Interfaces.IRepositories;
using Core.Interfaces.IServices;
using Core.Models;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<Product>> GetAllAsync() =>
        await _productRepository.GetAllAsync();

    public async Task<Product?> GetByIdAsync(int id) =>
        await _productRepository.GetByIdAsync(id);

    public async Task AddAsync(Product product) =>
        await _productRepository.AddAsync(product);

    public async Task UpdateAsync(Product product) =>
        await _productRepository.UpdateAsync(product);

    public async Task DeleteAsync(int id) =>
        await _productRepository.DeleteAsync(id);
}