using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.DataAccess.DAOs;

public class LinkDAO : GenericDAO<Link>
{
    public LinkDAO(LinkBoxDbContext context) : base(context)
    {
    }

    public async Task<List<Link>> GetByUserIdAsync(int userId)
    {
        return await DbSet
            .Include(l => l.Category)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Link>> GetPublicLinksAsync()
    {
        return await DbSet
            .Include(l => l.User)
            .Include(l => l.Category)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .Where(l => l.Visibility == Visibility.Public)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
    }

    public async Task<Link?> GetByIdWithDetailsAsync(int id)
    {
        return await DbSet
            .Include(l => l.User)
            .Include(l => l.Category)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<List<Link>> SearchAsync(int userId, string? keyword, int? categoryId, Platform? platform)
    {
        var query = DbSet
            .Include(l => l.Category)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .Where(l => l.UserId == userId);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(l => l.Title.Contains(keyword) || (l.Note != null && l.Note.Contains(keyword)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(l => l.CategoryId == categoryId.Value);
        }

        if (platform.HasValue)
        {
            query = query.Where(l => l.Platform == platform.Value);
        }

        return await query.OrderByDescending(l => l.CreatedAt).ToListAsync();
    }
}
