using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess.DAOs;

public class CategoryDAO : GenericDAO<Category>
{
    public CategoryDAO(LinkBoxDbContext context) : base(context)
    {
    }

    public async Task<List<Category>> GetByUserIdAsync(int userId)
    {
        return await DbSet
            .Include(c => c.Links)
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
