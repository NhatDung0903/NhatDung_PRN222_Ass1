using NhatDung.BusinessObject.Entities;
using NhatDung.Repository.Interfaces;
using NhatDung.Service.Interfaces;

namespace NhatDung.Service.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public Task<List<Category>> GetAllAsync() => _categoryRepository.GetAllAsync();

    public Task<List<Category>> GetActiveAsync() => _categoryRepository.GetActiveAsync();

    public Task<Category?> GetByIdAsync(short id) => _categoryRepository.GetByIdAsync(id);

    public Task<List<Category>> SearchAsync(string? keyword, bool? isActive) => _categoryRepository.SearchAsync(keyword, isActive);

    public async Task CreateAsync(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);
        var categories = await _categoryRepository.GetAllAsync();
        if (categories.Any(c => string.Equals(c.CategoryName, category.CategoryName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Tên danh mục đã tồn tại.");
        }

        category.CategoryDescription ??= string.Empty;
        if (!category.IsActive.HasValue)
        {
            category.IsActive = true;
        }

        await _categoryRepository.AddAsync(category);
    }

    public async Task UpdateAsync(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);
        var existing = await _categoryRepository.GetByIdAsync(category.CategoryId) ?? throw new InvalidOperationException("Danh mục không tồn tại.");

        var categories = await _categoryRepository.GetAllAsync();
        if (categories.Any(c => c.CategoryId != category.CategoryId && string.Equals(c.CategoryName, category.CategoryName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Tên danh mục đã tồn tại.");
        }

        existing.CategoryName = category.CategoryName;
        existing.CategoryDescription = category.CategoryDescription;
        existing.IsActive = category.IsActive;
        existing.ParentCategoryId = category.ParentCategoryId;

        await _categoryRepository.UpdateAsync(existing);
    }

    public Task DeleteAsync(short id) => _categoryRepository.DeleteAsync(id);
}
