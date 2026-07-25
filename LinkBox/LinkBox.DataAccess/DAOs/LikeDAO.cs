using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess.DAOs;

public class LikeDAO : GenericDAO<Like>
{
    public LikeDAO(LinkBoxDbContext context) : base(context)
    {
    }

    public async Task<Like?> GetByUserAndLinkAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(
            l => l.UserId == userId && l.LinkId == linkId,
            cancellationToken);
    }

    public async Task<int> CountByLinkIdAsync(
        int linkId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.CountAsync(l => l.LinkId == linkId, cancellationToken);
    }

    public async Task<bool> IsLikedByUserAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(
            l => l.UserId == userId && l.LinkId == linkId,
            cancellationToken);
    }

    public async Task AddIfMissingAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
    {
        if (await IsLikedByUserAsync(userId, linkId, cancellationToken))
        {
            return;
        }

        var like = new Like
        {
            UserId = userId,
            LinkId = linkId,
            CreatedAt = DateTime.UtcNow
        };
        DbSet.Add(like);

        try
        {
            await Context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            Context.Entry(like).State = EntityState.Detached;
            if (!await IsLikedByUserAsync(userId, linkId, cancellationToken))
            {
                throw;
            }
        }
    }

    public async Task RemoveIfPresentAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
    {
        await DbSet
            .Where(l => l.UserId == userId && l.LinkId == linkId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
