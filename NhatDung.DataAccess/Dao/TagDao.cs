using Microsoft.EntityFrameworkCore;
using NhatDung.BusinessObject;
using NhatDung.BusinessObject.Entities;

namespace NhatDung.DataAccess.Dao;

public sealed class TagDao
{
    private static readonly Lazy<TagDao> LazyInstance = new(() => new TagDao());

    public static TagDao Instance => LazyInstance.Value;

    private TagDao()
    {
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        using var context = DbContextFactory.CreateContext();
        return await context.Tags
            .OrderBy(t => t.TagName)
            .ToListAsync();
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        using var context = DbContextFactory.CreateContext();
        return await context.Tags
            .Include(t => t.NewsTags)
            .FirstOrDefaultAsync(t => t.TagId == id);
    }

    public async Task<List<Tag>> SearchAsync(string? keyword)
    {
        using var context = DbContextFactory.CreateContext();
        var query = context.Tags.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim().ToLower();
            query = query.Where(t =>
                (t.TagName != null && t.TagName.ToLower().Contains(keyword)) ||
                (t.Note != null && t.Note.ToLower().Contains(keyword)));
        }

        return await query.OrderBy(t => t.TagName).ToListAsync();
    }

    public async Task AddAsync(Tag tag)
    {
        using var context = DbContextFactory.CreateContext();
        context.Tags.Add(tag);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tag tag)
    {
        using var context = DbContextFactory.CreateContext();
        context.Tags.Update(tag);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var context = DbContextFactory.CreateContext();
        var entity = await context.Tags
            .Include(t => t.NewsTags)
            .FirstOrDefaultAsync(t => t.TagId == id);

        if (entity == null)
        {
            return;
        }

        if (entity.NewsTags.Any())
        {
            throw new InvalidOperationException("Không thể xóa tag đang được gắn với bài viết.");
        }

        context.Tags.Remove(entity);
        await context.SaveChangesAsync();
    }
}
