using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages;

public class IndexModel : PageModel
{
    private readonly CategoryApiService _categoryApiService;
    private readonly DashboardApiService _dashboardApiService;

    public IndexModel(
        CategoryApiService categoryApiService,
        DashboardApiService dashboardApiService)
    {
        _categoryApiService = categoryApiService;
        _dashboardApiService = dashboardApiService;
    }

    public int TotalCategories { get; private set; }
    public PublicDashboardStatsDto? PublicStats { get; private set; }
    public string? PublicStatsError { get; private set; }
    public bool IsAuthenticated => User.Identity?.IsAuthenticated == true;
    public string UserName => User.Identity?.Name ?? "User";

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var publicStatsTask =
            _dashboardApiService.GetPublicStatsAsync(cancellationToken);

        if (IsAuthenticated)
        {
            var (categories, _, _) = await _categoryApiService.GetCategoriesAsync();
            TotalCategories = categories?.Count ?? 0;
        }

        var (publicStats, _, publicStatsError) = await publicStatsTask;
        PublicStats = publicStats;
        PublicStatsError = publicStats is null
            ? publicStatsError ?? "Community statistics are unavailable."
            : null;
    }
}
