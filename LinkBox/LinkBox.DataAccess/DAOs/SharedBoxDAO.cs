using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBox.BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace LinkBox.DataAccess.DAOs;

public class SharedBoxDAO : GenericDAO<SharedBox>
{
    public SharedBoxDAO(LinkBoxDbContext context) : base(context)
    {
    }

    public async Task<SharedBox> CreateAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default)
    {
        Context.SharedBoxes.Add(sharedBox);
        await Context.SaveChangesAsync(cancellationToken);
        return sharedBox;
    }

    public async Task UpdateAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default)
    {
        if (Context.Entry(sharedBox).State == EntityState.Detached)
        {
            Context.SharedBoxes.Attach(sharedBox);
        }

        Context.Entry(sharedBox).Property(box => box.Name).IsModified = true;
        Context.Entry(sharedBox).Property(box => box.Description).IsModified = true;
        Context.Entry(sharedBox).Property(box => box.UpdatedAt).IsModified = true;
        await Context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default)
    {
        Context.SharedBoxes.Remove(sharedBox);
        await Context.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResponse<SharedBox>> GetAccessiblePageAsync(
        int userId,
        SharedBoxFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Where(box =>
                box.OwnerId == userId
                || box.Members.Any(member => member.UserId == userId));

        query = filter.Scope switch
        {
            "owned" => query.Where(box => box.OwnerId == userId),
            "joined" => query.Where(box =>
                box.OwnerId != userId
                && box.Members.Any(member => member.UserId == userId)),
            _ => query
        };

        var keyword = filter.SearchKeyword?.Trim();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(box =>
                box.Name.Contains(keyword)
                || (box.Description != null && box.Description.Contains(keyword))
                || box.Owner.Username.Contains(keyword));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        query = ApplySort(query, filter.SortBy, filter.IsDescending);

        var items = await query
            .Include(box => box.Owner)
            .Include(box => box.Members)
            .Include(box => box.SharedBoxLinks)
            .AsSplitQuery()
            .Skip((filter.PageIndex - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<SharedBox>(
            items,
            totalCount,
            filter.PageIndex,
            filter.PageSize);
    }

    public async Task<SharedBox?> GetAccessibleByIdWithDetailsAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await BuildDetailsQuery()
            .FirstOrDefaultAsync(
                box => box.Id == id
                    && (box.OwnerId == userId
                        || box.Members.Any(member => member.UserId == userId)),
                cancellationToken);
    }

    public async Task<SharedBox?> GetOwnedByIdWithDetailsAsync(
        int id,
        int ownerId,
        CancellationToken cancellationToken = default)
    {
        return await BuildDetailsQuery()
            .FirstOrDefaultAsync(
                box => box.Id == id && box.OwnerId == ownerId,
                cancellationToken);
    }

    public async Task<bool> AddMemberIfMissingAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (await Context.SharedBoxMembers.AnyAsync(
            member => member.SharedBoxId == sharedBoxId && member.UserId == userId,
            cancellationToken))
        {
            return false;
        }

        var member = new SharedBoxMember
        {
            SharedBoxId = sharedBoxId,
            UserId = userId,
            JoinedAt = DateTime.UtcNow
        };

        Context.SharedBoxMembers.Add(member);
        try
        {
            await Context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            Context.Entry(member).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<bool> RemoveMemberAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var deleted = await Context.SharedBoxMembers
            .Where(member =>
                member.SharedBoxId == sharedBoxId
                && member.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted > 0;
    }

    public async Task<bool> AddLinkIfMissingAsync(
        int sharedBoxId,
        int linkId,
        int addedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (await Context.SharedBoxLinks.AnyAsync(
            item => item.SharedBoxId == sharedBoxId && item.LinkId == linkId,
            cancellationToken))
        {
            return false;
        }

        var sharedLink = new SharedBoxLink
        {
            SharedBoxId = sharedBoxId,
            LinkId = linkId,
            AddedByUserId = addedByUserId,
            AddedAt = DateTime.UtcNow
        };

        Context.SharedBoxLinks.Add(sharedLink);
        try
        {
            await Context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            Context.Entry(sharedLink).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<bool> RemoveLinkAsync(
        int sharedBoxId,
        int linkId,
        CancellationToken cancellationToken = default)
    {
        var deleted = await Context.SharedBoxLinks
            .Where(item =>
                item.SharedBoxId == sharedBoxId
                && item.LinkId == linkId)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted > 0;
    }

    private IQueryable<SharedBox> BuildDetailsQuery()
    {
        return DbSet
            .Include(box => box.Owner)
            .Include(box => box.Members).ThenInclude(member => member.User)
            .Include(box => box.SharedBoxLinks).ThenInclude(item => item.Link)
            .Include(box => box.SharedBoxLinks).ThenInclude(item => item.AddedByUser)
            .AsSplitQuery();
    }

    private static IQueryable<SharedBox> ApplySort(
        IQueryable<SharedBox> query,
        string? sortBy,
        bool isDescending)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "name" => isDescending
                ? query.OrderByDescending(box => box.Name).ThenByDescending(box => box.Id)
                : query.OrderBy(box => box.Name).ThenBy(box => box.Id),
            "createdat" => isDescending
                ? query.OrderByDescending(box => box.CreatedAt).ThenByDescending(box => box.Id)
                : query.OrderBy(box => box.CreatedAt).ThenBy(box => box.Id),
            _ => isDescending
                ? query.OrderByDescending(box => box.UpdatedAt ?? box.CreatedAt)
                    .ThenByDescending(box => box.Id)
                : query.OrderBy(box => box.UpdatedAt ?? box.CreatedAt)
                    .ThenBy(box => box.Id)
        };
    }
}
