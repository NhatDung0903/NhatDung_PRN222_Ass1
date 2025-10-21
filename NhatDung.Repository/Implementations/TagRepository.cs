using NhatDung.BusinessObject.Entities;
using NhatDung.DataAccess.Dao;
using NhatDung.Repository.Interfaces;

namespace NhatDung.Repository.Implementations;

public class TagRepository : ITagRepository
{
    private readonly TagDao _dao = TagDao.Instance;

    public Task<List<Tag>> GetAllAsync() => _dao.GetAllAsync();

    public Task<Tag?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

    public Task<List<Tag>> SearchAsync(string? keyword) => _dao.SearchAsync(keyword);

    public Task AddAsync(Tag tag) => _dao.AddAsync(tag);

    public Task UpdateAsync(Tag tag) => _dao.UpdateAsync(tag);

    public Task DeleteAsync(int id) => _dao.DeleteAsync(id);
}
