using Core.Interfaces.IRepositories;
using Core.Interfaces.IServices;
using Core.Models;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<Category>> GetAllAsync() =>
        await _categoryRepository.GetAllAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await _categoryRepository.GetByIdAsync(id);

    public async Task AddAsync(Category category) =>
        await _categoryRepository.AddAsync(category);

    public async Task UpdateAsync(Category category) =>
        await _categoryRepository.UpdateAsync(category);

    public async Task DeleteAsync(int id) =>
        await _categoryRepository.DeleteAsync(id);
}