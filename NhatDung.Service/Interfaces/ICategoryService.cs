using NhatDung.BusinessObject.Entities;

namespace NhatDung.Service.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<List<Category>> GetActiveAsync();
    Task<Category?> GetByIdAsync(short id);
    Task<List<Category>> SearchAsync(string? keyword, bool? isActive);
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(short id);
}
