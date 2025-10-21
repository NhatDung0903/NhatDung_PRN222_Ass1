using System.Linq;
using NhatDung.BusinessObject.Entities;
using NhatDung.Repository.Interfaces;
using NhatDung.Service.Interfaces;
using NhatDung.Service.Models;

namespace NhatDung.Service.Implementations;

public class NewsService : INewsService
{
    private readonly INewsArticleRepository _newsRepository;

    public NewsService(INewsArticleRepository newsRepository)
    {
        _newsRepository = newsRepository;
    }

    public Task<List<NewsArticle>> GetActiveNewsAsync(string? keyword, short? categoryId)
        => _newsRepository.SearchAsync(keyword, categoryId, true, null, null);

    public Task<List<NewsArticle>> SearchNewsAsync(string? keyword, short? categoryId, bool? status, DateTime? from, DateTime? to)
        => _newsRepository.SearchAsync(keyword, categoryId, status, from, to);

    public Task<List<NewsArticle>> GetHistoryAsync(short creatorId)
        => _newsRepository.GetByCreatorAsync(creatorId);

    public Task<NewsArticle?> GetByIdAsync(string id)
        => _newsRepository.GetByIdAsync(id);

    public async Task<string> CreateAsync(NewsArticle article, IEnumerable<int> tagIds)
    {
        ArgumentNullException.ThrowIfNull(article);
        if (string.IsNullOrWhiteSpace(article.Headline))
        {
            throw new ArgumentException("Tiêu đề không được bỏ trống", nameof(article));
        }

        if (article.CreatedById is null)
        {
            throw new InvalidOperationException("Bài viết cần có người tạo.");
        }

        var now = DateTime.UtcNow;
        article.NewsArticleId = await GenerateSequentialIdAsync();
        article.CreatedDate = now;
        article.ModifiedDate = now;

        await _newsRepository.AddAsync(article, tagIds ?? Array.Empty<int>());
        return article.NewsArticleId;
    }

    public async Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds)
    {
        ArgumentNullException.ThrowIfNull(article);
        var existing = await _newsRepository.GetByIdAsync(article.NewsArticleId) ?? throw new InvalidOperationException("Bài viết không tồn tại.");

        existing.NewsTitle = article.NewsTitle;
        existing.Headline = article.Headline;
        existing.NewsContent = article.NewsContent;
        existing.NewsSource = article.NewsSource;
        existing.CategoryId = article.CategoryId;
        existing.NewsStatus = article.NewsStatus;
        existing.UpdatedById = article.UpdatedById;
        existing.ModifiedDate = DateTime.UtcNow;

        await _newsRepository.UpdateAsync(existing, tagIds ?? Array.Empty<int>());
    }

    public Task DeleteAsync(string id) => _newsRepository.DeleteAsync(id);

    public async Task<List<NewsStatisticItem>> GetStatisticAsync(DateTime? from, DateTime? to)
    {
        var data = await _newsRepository.SearchAsync(null, null, null, from, to);

        var grouped = data
            .Where(n => n.CreatedBy != null)
            .GroupBy(n => n.CreatedById)
            .Select(g => new NewsStatisticItem
            {
                CreatorId = g.Key,
                CreatorName = g.First().CreatedBy?.AccountName ?? g.First().CreatedBy?.AccountEmail ?? "Chưa rõ",
                CreatorEmail = g.First().CreatedBy?.AccountEmail ?? string.Empty,
                TotalArticles = g.Count(),
                LatestCreatedDate = g.Max(n => n.CreatedDate)
            })
            .OrderByDescending(item => item.TotalArticles)
            .ThenByDescending(item => item.LatestCreatedDate)
            .ToList();

        return grouped;
    }

    private async Task<string> GenerateSequentialIdAsync()
    {
        var existingArticles = await _newsRepository.SearchAsync(null, null, null, null, null);

        var maxNumericId = existingArticles
            .Select(article => int.TryParse(article.NewsArticleId, out var numericId) ? numericId : 0)
            .DefaultIfEmpty(0)
            .Max();

        return (maxNumericId + 1).ToString();
    }
}
