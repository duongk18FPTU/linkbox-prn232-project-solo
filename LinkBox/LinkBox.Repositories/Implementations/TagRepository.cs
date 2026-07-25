using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class TagRepository : ITagRepository
{
    private readonly TagDAO _tagDAO;

    public TagRepository(TagDAO tagDAO)
    {
        _tagDAO = tagDAO;
    }

    public async Task<List<Tag>> GetAllAsync() => await _tagDAO.GetAllAsync();
    public async Task<Tag?> GetByIdAsync(int id) => await _tagDAO.GetByIdAsync(id);
    public async Task<Tag?> GetByNameAsync(string name) => await _tagDAO.GetByNameAsync(name);
    public async Task<Tag> GetOrCreateAsync(string name) => await _tagDAO.GetOrCreateAsync(name);
    public async Task<List<Tag>> SearchAsync(string query, int limit = 10) => await _tagDAO.SearchAsync(query, limit);
    public async Task<Tag> CreateAsync(Tag tag) => await _tagDAO.CreateAsync(tag);
    public async Task DeleteAsync(Tag tag) => await _tagDAO.DeleteAsync(tag);
}
