using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess.DAOs;

public class LikeDAO : GenericDAO<Like>
{
    public LikeDAO(LinkBoxDbContext context) : base(context)
    {
    }

    public async Task<Like?> GetByUserAndLinkAsync(int userId, int linkId)
    {
        return await DbSet.FirstOrDefaultAsync(l => l.UserId == userId && l.LinkId == linkId);
    }

    public async Task<int> CountByLinkIdAsync(int linkId)
    {
        return await DbSet.CountAsync(l => l.LinkId == linkId);
    }

    public async Task<bool> IsLikedByUserAsync(int userId, int linkId)
    {
        return await DbSet.AnyAsync(l => l.UserId == userId && l.LinkId == linkId);
    }
}
