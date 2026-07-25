using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess.DAOs;

public class TagDAO : GenericDAO<Tag>
{
    public TagDAO(LinkBoxDbContext context) : base(context)
    {
    }

    private static string Normalize(string name) =>
        name.Trim().ToLowerInvariant();

    public async Task<Tag?> GetByNameAsync(string name)
    {
        var normalized = Normalize(name);
        return await DbSet.FirstOrDefaultAsync(t => t.Name == normalized);
    }

    public async Task<Tag> GetOrCreateAsync(string name)
    {
        var normalized = Normalize(name);
        var tag = await GetByNameAsync(normalized);
        if (tag == null)
        {
            tag = new Tag { Name = normalized };
            await CreateAsync(tag);
        }
        return tag;
    }

    /// <summary>
    /// Returns up to <paramref name="limit"/> tags whose names start with the query prefix.
    /// </summary>
    public async Task<List<Tag>> SearchAsync(string query, int limit = 10)
    {
        var normalized = Normalize(query);
        return await DbSet
            .Where(t => t.Name.StartsWith(normalized))
            .OrderBy(t => t.Name)
            .Take(limit)
            .ToListAsync();
    }
}
