using LinkBox.BusinessObjects.Entities;

namespace LinkBox.Repositories.Interfaces;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync();
    Task<Tag?> GetByIdAsync(int id);
    Task<Tag?> GetByNameAsync(string name);
    Task<Tag> GetOrCreateAsync(string name);
    Task<List<Tag>> SearchAsync(string query, int limit = 10);
    Task<Tag> CreateAsync(Tag tag);
    Task DeleteAsync(Tag tag);
}
