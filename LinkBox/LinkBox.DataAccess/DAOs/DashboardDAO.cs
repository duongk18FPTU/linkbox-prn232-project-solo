using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBox.BusinessObjects.Enums;
using Microsoft.EntityFrameworkCore;

namespace LinkBox.DataAccess.DAOs;

public class DashboardDAO
{
    private readonly LinkBoxDbContext _context;

    public DashboardDAO(LinkBoxDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDto> GetUserStatsAsync(
        int userId,
        DateTime rangeStartUtc,
        DateTime rangeEndUtc,
        CancellationToken cancellationToken = default)
    {
        var totalLinks = await _context.Links
            .CountAsync(link => link.UserId == userId, cancellationToken);
        var totalCategories = await _context.Categories
            .CountAsync(category => category.UserId == userId, cancellationToken);
        var totalSharedBoxes = await _context.SharedBoxes
            .CountAsync(
                box => box.OwnerId == userId
                    || box.Members.Any(member => member.UserId == userId),
                cancellationToken);
        var totalPublicLinks = await _context.Links
            .CountAsync(
                link => link.UserId == userId
                    && link.Visibility == Visibility.Public,
                cancellationToken);
        var totalLikesReceived = await _context.Likes
            .CountAsync(like => like.Link.UserId == userId, cancellationToken);

        var platformAggregates = await _context.Links
            .AsNoTracking()
            .Where(link => link.UserId == userId)
            .GroupBy(link => link.Platform)
            .Select(group => new PlatformAggregate
            {
                Platform = group.Key,
                LinkCount = group.Count()
            })
            .OrderByDescending(item => item.LinkCount)
            .ThenBy(item => item.Platform)
            .ToListAsync(cancellationToken);

        var dailyAggregates = await _context.Links
            .AsNoTracking()
            .Where(link =>
                link.UserId == userId
                && link.CreatedAt >= rangeStartUtc
                && link.CreatedAt < rangeEndUtc)
            .GroupBy(link => link.CreatedAt.Date)
            .Select(group => new DailyAggregate
            {
                DateUtc = group.Key,
                LinkCount = group.Count()
            })
            .ToListAsync(cancellationToken);

        var topCategories = await _context.Categories
            .AsNoTracking()
            .Where(category =>
                category.UserId == userId
                && category.Links.Any())
            .Select(category => new TopCategoryDto
            {
                CategoryName = category.Name,
                LinkCount = category.Links.Count
            })
            .OrderByDescending(category => category.LinkCount)
            .ThenBy(category => category.CategoryName)
            .Take(5)
            .ToListAsync(cancellationToken);

        var dailyCounts = dailyAggregates.ToDictionary(
            item => item.DateUtc.Date,
            item => item.LinkCount);
        var linksByDay = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var date = rangeStartUtc.Date.AddDays(offset);
                return new DailyLinkCountDto
                {
                    DateUtc = DateTime.SpecifyKind(date, DateTimeKind.Utc),
                    LinkCount = dailyCounts.GetValueOrDefault(date)
                };
            })
            .ToList();

        return new DashboardStatsDto
        {
            TotalLinks = totalLinks,
            TotalCategories = totalCategories,
            TotalSharedBoxes = totalSharedBoxes,
            TotalPublicLinks = totalPublicLinks,
            TotalLikesReceived = totalLikesReceived,
            LinksByPlatform = platformAggregates
                .Select(item => new PlatformLinkCountDto
                {
                    Platform = item.Platform.ToString(),
                    LinkCount = item.LinkCount
                })
                .ToList(),
            LinksByDay = linksByDay,
            TopCategories = topCategories
        };
    }

    public async Task<PublicDashboardStatsDto> GetPublicStatsAsync(
        CancellationToken cancellationToken = default)
    {
        var totalUsers = await _context.Users.CountAsync(cancellationToken);
        var totalPublicLinks = await _context.Links.CountAsync(
            link => link.Visibility == Visibility.Public,
            cancellationToken);
        var totalPublicLikes = await _context.Likes.CountAsync(
            like => like.Link.Visibility == Visibility.Public,
            cancellationToken);
        var totalActiveTags = await _context.Tags.CountAsync(
            tag => tag.LinkTags.Any(
                item => item.Link.Visibility == Visibility.Public),
            cancellationToken);

        var topContributors = await _context.Users
            .AsNoTracking()
            .Where(user => user.Links.Any(
                link => link.Visibility == Visibility.Public))
            .Select(user => new TopContributorDto
            {
                Username = user.Username,
                PublicLinkCount = user.Links.Count(
                    link => link.Visibility == Visibility.Public),
                LikeCount = user.Links
                    .Where(link => link.Visibility == Visibility.Public)
                    .SelectMany(link => link.Likes)
                    .Count()
            })
            .OrderByDescending(user => user.PublicLinkCount)
            .ThenByDescending(user => user.LikeCount)
            .ThenBy(user => user.Username)
            .Take(5)
            .ToListAsync(cancellationToken);

        var trendingTags = await _context.Tags
            .AsNoTracking()
            .Where(tag => tag.LinkTags.Any(
                item => item.Link.Visibility == Visibility.Public))
            .Select(tag => new TrendingTagDto
            {
                TagName = tag.Name,
                PublicLinkCount = tag.LinkTags.Count(
                    item => item.Link.Visibility == Visibility.Public)
            })
            .OrderByDescending(tag => tag.PublicLinkCount)
            .ThenBy(tag => tag.TagName)
            .Take(8)
            .ToListAsync(cancellationToken);

        return new PublicDashboardStatsDto
        {
            TotalUsers = totalUsers,
            TotalPublicLinks = totalPublicLinks,
            TotalPublicLikes = totalPublicLikes,
            TotalActiveTags = totalActiveTags,
            TopContributors = topContributors,
            TrendingTags = trendingTags
        };
    }

    private sealed class PlatformAggregate
    {
        public Platform Platform { get; set; }
        public int LinkCount { get; set; }
    }

    private sealed class DailyAggregate
    {
        public DateTime DateUtc { get; set; }
        public int LinkCount { get; set; }
    }
}
