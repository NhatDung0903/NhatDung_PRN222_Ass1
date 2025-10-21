using NhatDung.BusinessObject.Entities;
using NhatDung.DataAccess.Dao;
using NhatDung.Repository.Interfaces;

namespace NhatDung.Repository.Implementations;

public class CategoryRepository : ICategoryRepository
{
    private readonly CategoryDao _dao = CategoryDao.Instance;

    public Task<List<Category>> GetAllAsync() => _dao.GetAllAsync();

    public Task<List<Category>> GetActiveAsync() => _dao.GetActiveAsync();

    public Task<Category?> GetByIdAsync(short id) => _dao.GetByIdAsync(id);

    public Task<List<Category>> SearchAsync(string? keyword, bool? isActive) => _dao.SearchAsync(keyword, isActive);

    public Task AddAsync(Category category) => _dao.AddAsync(category);

    public Task UpdateAsync(Category category) => _dao.UpdateAsync(category);

    public Task DeleteAsync(short id) => _dao.DeleteAsync(id);
}
