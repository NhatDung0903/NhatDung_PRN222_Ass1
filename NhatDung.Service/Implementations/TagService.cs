using NhatDung.BusinessObject.Entities;
using NhatDung.Repository.Interfaces;
using NhatDung.Service.Interfaces;

namespace NhatDung.Service.Implementations;

public class TagService : ITagService
{
    private readonly ITagRepository _tagRepository;

    public TagService(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public Task<List<Tag>> GetAllAsync() => _tagRepository.GetAllAsync();

    public Task<List<Tag>> SearchAsync(string? keyword) => _tagRepository.SearchAsync(keyword);
}
