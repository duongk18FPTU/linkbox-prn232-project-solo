using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBox.Repositories;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly ILinkRepository _linkRepository;
    private readonly ICategoryRepository _categoryRepository;

    public DashboardService(ILinkRepository linkRepository, ICategoryRepository categoryRepository)
    {
        _linkRepository = linkRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<DashboardStatsDto> GetUserStatsAsync(int userId)
    {
        var links = await _linkRepository.GetByUserIdAsync(userId);
        var categories = await _categoryRepository.GetByUserIdAsync(userId);

        var stats = new DashboardStatsDto
        {
            TotalLinks = links.Count,
            TotalCategories = categories.Count,
            TotalLikes = links.Sum(l => l.Likes?.Count ?? 0)
        };

        // Group by platform
        stats.LinksByPlatform = links
            .GroupBy(l => l.Platform.ToString())
            .ToDictionary(g => g.Key, g => g.Count());

        // Group by day of week
        stats.LinksByDayOfWeek = links
            .GroupBy(l => l.CreatedAt.DayOfWeek.ToString())
            .ToDictionary(g => g.Key, g => g.Count());

        // Top categories
        stats.TopCategories = categories
            .Select(c => new TopCategoryDto
            {
                CategoryName = c.Name,
                LinkCount = c.Links?.Count ?? 0
            })
            .OrderByDescending(tc => tc.LinkCount)
            .Take(5)
            .ToList();

        return stats;
    }
}
