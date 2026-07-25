using LinkBox.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// Provides aggregate-only dashboard data. Personal statistics always use
/// the authenticated user identifier from the validated JWT.
/// </summary>
[Authorize]
public class DashboardController : BaseApiController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserStats(
        CancellationToken cancellationToken)
    {
        var stats = await _dashboardService.GetUserStatsAsync(
            CurrentUserId,
            cancellationToken);

        return OkResponse(stats, "Dashboard statistics retrieved successfully.");
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<IActionResult> GetPublicStats(
        CancellationToken cancellationToken)
    {
        var stats = await _dashboardService.GetPublicStatsAsync(cancellationToken);
        return OkResponse(
            stats,
            "Public community statistics retrieved successfully.");
    }
}
