using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess.DAOs;

public class TagDAO : GenericDAO<Tag>
{
    public TagDAO(LinkBoxDbContext context) : base(context)
    {
    }

    public async Task<Tag?> GetByNameAsync(string name)
    {
        return await DbSet.FirstOrDefaultAsync(t => t.Name == name);
    }

    public async Task<Tag> GetOrCreateAsync(string name)
    {
        var tag = await GetByNameAsync(name);
        if (tag == null)
        {
            tag = new Tag { Name = name };
            await CreateAsync(tag);
        }
        return tag;
    }
}
