using NhatDung.BusinessObject.Entities;

namespace NhatDung.Repository.Interfaces;

public interface INewsArticleRepository
{
    Task<List<NewsArticle>> GetActiveAsync();
    Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId, bool? status, DateTime? from, DateTime? to);
    Task<List<NewsArticle>> GetByCreatorAsync(short creatorId);
    Task<NewsArticle?> GetByIdAsync(string id);
    Task AddAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task DeleteAsync(string id);
}
