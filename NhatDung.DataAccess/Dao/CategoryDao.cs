using Microsoft.EntityFrameworkCore;
using NhatDung.BusinessObject;
using NhatDung.BusinessObject.Entities;

namespace NhatDung.DataAccess.Dao;

public sealed class CategoryDao
{
    private static readonly Lazy<CategoryDao> LazyInstance = new(() => new CategoryDao());

    public static CategoryDao Instance => LazyInstance.Value;

    private CategoryDao()
    {
    }

    public async Task<List<Category>> GetAllAsync()
    {
        using var context = DbContextFactory.CreateContext();
        return await context.Categories
            .OrderByDescending(c => c.IsActive)
            .ThenBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task<List<Category>> GetActiveAsync()
    {
        using var context = DbContextFactory.CreateContext();
        return await context.Categories
            .Where(c => c.IsActive == true)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(short id)
    {
        using var context = DbContextFactory.CreateContext();
        return await context.Categories
            .Include(c => c.NewsArticles)
            .FirstOrDefaultAsync(c => c.CategoryId == id);
    }

    public async Task<List<Category>> SearchAsync(string? keyword, bool? isActive)
    {
        using var context = DbContextFactory.CreateContext();
        var query = context.Categories.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim().ToLower();
            query = query.Where(c =>
                c.CategoryName.ToLower().Contains(keyword) ||
                c.CategoryDescription.ToLower().Contains(keyword));
        }

        if (isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == isActive);
        }

        return await query
            .OrderByDescending(c => c.IsActive)
            .ThenBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task AddAsync(Category category)
    {
        using var context = DbContextFactory.CreateContext();
        context.Categories.Add(category);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        using var context = DbContextFactory.CreateContext();
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(short id)
    {
        using var context = DbContextFactory.CreateContext();
        var entity = await context.Categories
            .Include(c => c.NewsArticles)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (entity == null)
        {
            return;
        }

        if (entity.NewsArticles.Any())
        {
            throw new InvalidOperationException("Không thể xóa danh mục đang được sử dụng trong bài viết.");
        }

        context.Categories.Remove(entity);
        await context.SaveChangesAsync();
    }
}
