using Microsoft.EntityFrameworkCore;
using NhatDung.BusinessObject;
using NhatDung.BusinessObject.Entities;

namespace NhatDung.DataAccess.Dao;

public sealed class NewsArticleDao
{
    private static readonly Lazy<NewsArticleDao> LazyInstance = new(() => new NewsArticleDao());

    public static NewsArticleDao Instance => LazyInstance.Value;

    private NewsArticleDao()
    {
    }

    public async Task<List<NewsArticle>> GetActiveAsync()
    {
        using var context = DbContextFactory.CreateContext();
        return await context.NewsArticles
            .Where(n => n.NewsStatus == true)
            .Include(n => n.Category)
            .Include(n => n.NewsTags)
            .ThenInclude(nt => nt.Tag)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();
    }

    public async Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId, bool? status, DateTime? from, DateTime? to)
    {
        using var context = DbContextFactory.CreateContext();
        var query = context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Include(n => n.NewsTags)
            .ThenInclude(nt => nt.Tag)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim().ToLower();
            query = query.Where(n =>
                (n.NewsTitle != null && n.NewsTitle.ToLower().Contains(keyword)) ||
                (n.Headline.ToLower().Contains(keyword)) ||
                (n.NewsContent != null && n.NewsContent.ToLower().Contains(keyword)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(n => n.CategoryId == categoryId);
        }

        if (status.HasValue)
        {
            query = query.Where(n => n.NewsStatus == status);
        }

        if (from.HasValue)
        {
            query = query.Where(n => n.CreatedDate >= from);
        }

        if (to.HasValue)
        {
            query = query.Where(n => n.CreatedDate <= to);
        }

        return await query
            .OrderByDescending(n => n.CreatedDate)
            .ThenByDescending(n => n.NewsArticleId)
            .ToListAsync();
    }

    public async Task<List<NewsArticle>> GetByCreatorAsync(short creatorId)
    {
        using var context = DbContextFactory.CreateContext();
        return await context.NewsArticles
            .Where(n => n.CreatedById == creatorId)
            .Include(n => n.Category)
            .Include(n => n.NewsTags)
            .ThenInclude(nt => nt.Tag)
            .OrderByDescending(n => n.ModifiedDate ?? n.CreatedDate)
            .ToListAsync();
    }

    public async Task<NewsArticle?> GetByIdAsync(string id)
    {
        using var context = DbContextFactory.CreateContext();
        return await context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Include(n => n.UpdatedBy)
            .Include(n => n.NewsTags)
            .ThenInclude(nt => nt.Tag)
            .FirstOrDefaultAsync(n => n.NewsArticleId == id);
    }

    public async Task AddAsync(NewsArticle article, IEnumerable<int> tagIds)
    {
        using var context = DbContextFactory.CreateContext();
        using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            context.NewsArticles.Add(article);
            await context.SaveChangesAsync();

            foreach (var tagId in tagIds.Distinct())
            {
                context.NewsTags.Add(new NewsTag
                {
                    NewsArticleId = article.NewsArticleId,
                    TagId = tagId
                });
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds)
    {
        using var context = DbContextFactory.CreateContext();
        using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            context.NewsArticles.Update(article);
            await context.SaveChangesAsync();

            var existingTags = context.NewsTags.Where(nt => nt.NewsArticleId == article.NewsArticleId);
            context.NewsTags.RemoveRange(existingTags);
            await context.SaveChangesAsync();

            foreach (var tagId in tagIds.Distinct())
            {
                context.NewsTags.Add(new NewsTag
                {
                    NewsArticleId = article.NewsArticleId,
                    TagId = tagId
                });
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(string id)
    {
        using var context = DbContextFactory.CreateContext();
        var entity = await context.NewsArticles
            .Include(n => n.NewsTags)
            .FirstOrDefaultAsync(n => n.NewsArticleId == id);

        if (entity == null)
        {
            return;
        }

        context.NewsTags.RemoveRange(entity.NewsTags);
        context.NewsArticles.Remove(entity);
        await context.SaveChangesAsync();
    }
}
