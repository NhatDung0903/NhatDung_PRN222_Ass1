using NhatDung.BusinessObject.Entities;

namespace NhatDung.Service.Interfaces;

public interface ITagService
{
    Task<List<Tag>> GetAllAsync();
    Task<List<Tag>> SearchAsync(string? keyword);
}
