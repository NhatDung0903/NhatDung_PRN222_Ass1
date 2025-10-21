using NhatDung.BusinessObject.Entities;
using NhatDung.DataAccess.Dao;
using NhatDung.Repository.Interfaces;

namespace NhatDung.Repository.Implementations;

public class NewsArticleRepository : INewsArticleRepository
{
    private readonly NewsArticleDao _dao = NewsArticleDao.Instance;

    public Task<List<NewsArticle>> GetActiveAsync() => _dao.GetActiveAsync();

    public Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId, bool? status, DateTime? from, DateTime? to)
        => _dao.SearchAsync(keyword, categoryId, status, from, to);

    public Task<List<NewsArticle>> GetByCreatorAsync(short creatorId) => _dao.GetByCreatorAsync(creatorId);

    public Task<NewsArticle?> GetByIdAsync(string id) => _dao.GetByIdAsync(id);

    public Task AddAsync(NewsArticle article, IEnumerable<int> tagIds) => _dao.AddAsync(article, tagIds);

    public Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds) => _dao.UpdateAsync(article, tagIds);

    public Task DeleteAsync(string id) => _dao.DeleteAsync(id);
}
