using NhatDung.BusinessObject.Entities;
using NhatDung.Service.Models;

namespace NhatDung.Service.Interfaces;

public interface INewsService
{
    Task<List<NewsArticle>> GetActiveNewsAsync(string? keyword, short? categoryId);
    Task<List<NewsArticle>> SearchNewsAsync(string? keyword, short? categoryId, bool? status, DateTime? from, DateTime? to);
    Task<List<NewsArticle>> GetHistoryAsync(short creatorId);
    Task<NewsArticle?> GetByIdAsync(string id);
    Task<string> CreateAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task DeleteAsync(string id);
    Task<List<NewsStatisticItem>> GetStatisticAsync(DateTime? from, DateTime? to);
}
