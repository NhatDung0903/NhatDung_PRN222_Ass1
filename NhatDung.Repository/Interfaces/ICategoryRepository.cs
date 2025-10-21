using NhatDung.BusinessObject.Entities;

namespace NhatDung.Repository.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<List<Category>> GetActiveAsync();
    Task<Category?> GetByIdAsync(short id);
    Task<List<Category>> SearchAsync(string? keyword, bool? isActive);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(short id);
}
