using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess.DAOs;

public class SharedBoxDAO : GenericDAO<SharedBox>
{
    public SharedBoxDAO(LinkBoxDbContext context) : base(context)
    {
    }

    public async Task<List<SharedBox>> GetByOwnerIdAsync(int ownerId)
    {
        return await DbSet
            .Include(sb => sb.Members).ThenInclude(m => m.User)
            .Include(sb => sb.SharedBoxLinks).ThenInclude(sbl => sbl.Link)
            .Where(sb => sb.OwnerId == ownerId)
            .OrderByDescending(sb => sb.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<SharedBox>> GetByMemberUserIdAsync(int userId)
    {
        return await DbSet
            .Include(sb => sb.Owner)
            .Include(sb => sb.Members).ThenInclude(m => m.User)
            .Include(sb => sb.SharedBoxLinks).ThenInclude(sbl => sbl.Link)
            .Where(sb => sb.Members.Any(m => m.UserId == userId) || sb.OwnerId == userId)
            .OrderByDescending(sb => sb.CreatedAt)
            .ToListAsync();
    }

    public async Task<SharedBox?> GetByIdWithDetailsAsync(int id)
    {
        return await DbSet
            .Include(sb => sb.Owner)
            .Include(sb => sb.Members).ThenInclude(m => m.User)
            .Include(sb => sb.SharedBoxLinks).ThenInclude(sbl => sbl.Link).ThenInclude(l => l.User)
            .Include(sb => sb.SharedBoxLinks).ThenInclude(sbl => sbl.AddedByUser)
            .FirstOrDefaultAsync(sb => sb.Id == id);
    }
}
