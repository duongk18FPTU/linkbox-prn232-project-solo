using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;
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

    public async Task<Link?> GetPublicByIdWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Include(l => l.User)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .AsSplitQuery()
            .FirstOrDefaultAsync(
                l => l.Id == id && l.Visibility == Visibility.Public,
                cancellationToken);
    }

    public async Task<Link?> GetOwnedByIdWithDetailsAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(l => l.Category)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .FirstOrDefaultAsync(
                l => l.Id == id && l.UserId == userId,
                cancellationToken);
    }

    public async Task<Link?> GetAccessibleForEmbedAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(
                link => link.Id == id
                    && (link.UserId == userId || link.Visibility == Visibility.Public),
                cancellationToken);
    }

    public async Task<PagedResponse<Link>> GetPublicEmbedPageAsync(
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Where(link => link.Visibility == Visibility.Public);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(link => link.Likes)
            .OrderByDescending(link => link.CreatedAt)
            .ThenByDescending(link => link.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<Link>(items, totalCount, pageIndex, pageSize);
    }

    public async Task<bool> ExistsByUrlAsync(
        int userId,
        string url,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.Where(l => l.UserId == userId && l.Url == url);
        if (excludeId.HasValue)
        {
            query = query.Where(l => l.Id != excludeId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<PagedResponse<Link>> GetOwnedPageAsync(
        int userId,
        LinkFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Where(l => l.UserId == userId);

        var keyword = filter.SearchKeyword?.Trim();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(l =>
                l.Title.Contains(keyword)
                || l.Url.Contains(keyword)
                || (l.Note != null && l.Note.Contains(keyword)));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(l => l.CategoryId == filter.CategoryId.Value);
        }

        var tag = filter.Tag?.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(tag))
        {
            query = query.Where(l => l.LinkTags.Any(lt => lt.Tag.Name == tag));
        }

        if (filter.Platform.HasValue)
        {
            query = query.Where(l => l.Platform == filter.Platform.Value);
        }

        if (filter.Visibility.HasValue)
        {
            query = query.Where(l => l.Visibility == filter.Visibility.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = ApplySort(query, filter.SortBy, filter.IsDescending);

        var items = await query
            .Include(l => l.Category)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .AsSplitQuery()
            .Skip((filter.PageIndex - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<Link>(items, totalCount, filter.PageIndex, filter.PageSize);
    }

    public async Task<PagedResponse<Link>> GetPublicPageAsync(
        DiscoverFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Where(l => l.Visibility == Visibility.Public);

        var keyword = filter.SearchKeyword?.Trim();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(l =>
                l.Title.Contains(keyword)
                || l.Url.Contains(keyword)
                || (l.Note != null && l.Note.Contains(keyword))
                || l.User.Username.Contains(keyword));
        }

        var tag = filter.Tag?.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(tag))
        {
            query = query.Where(l => l.LinkTags.Any(lt => lt.Tag.Name == tag));
        }

        if (filter.Platform.HasValue)
        {
            query = query.Where(l => l.Platform == filter.Platform.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        query = ApplyDiscoverSort(query, filter.SortBy);

        var items = await query
            .Include(l => l.User)
            .Include(l => l.LinkTags).ThenInclude(lt => lt.Tag)
            .Include(l => l.Likes)
            .AsSplitQuery()
            .Skip((filter.PageIndex - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<Link>(
            items,
            totalCount,
            filter.PageIndex,
            filter.PageSize);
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

    private static IQueryable<Link> ApplySort(
        IQueryable<Link> query,
        string? sortBy,
        bool isDescending)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "title" => isDescending
                ? query.OrderByDescending(l => l.Title).ThenByDescending(l => l.Id)
                : query.OrderBy(l => l.Title).ThenBy(l => l.Id),
            "platform" => isDescending
                ? query.OrderByDescending(l => l.Platform).ThenByDescending(l => l.CreatedAt)
                : query.OrderBy(l => l.Platform).ThenByDescending(l => l.CreatedAt),
            "updatedat" => isDescending
                ? query.OrderByDescending(l => l.UpdatedAt ?? l.CreatedAt).ThenByDescending(l => l.Id)
                : query.OrderBy(l => l.UpdatedAt ?? l.CreatedAt).ThenBy(l => l.Id),
            _ => isDescending
                ? query.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id)
                : query.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
        };
    }

    private static IQueryable<Link> ApplyDiscoverSort(
        IQueryable<Link> query,
        string? sortBy)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "oldest" => query
                .OrderBy(l => l.CreatedAt)
                .ThenBy(l => l.Id),
            "popular" => query
                .OrderByDescending(l => l.Likes.Count)
                .ThenByDescending(l => l.CreatedAt)
                .ThenByDescending(l => l.Id),
            "title" => query
                .OrderBy(l => l.Title)
                .ThenByDescending(l => l.CreatedAt)
                .ThenByDescending(l => l.Id),
            _ => query
                .OrderByDescending(l => l.CreatedAt)
                .ThenByDescending(l => l.Id)
        };
    }
}
