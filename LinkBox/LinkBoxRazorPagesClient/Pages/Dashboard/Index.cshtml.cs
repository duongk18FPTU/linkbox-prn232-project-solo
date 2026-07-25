using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Dashboard;

[Authorize]
public class IndexModel : PageModel
{
    private readonly DashboardApiService _dashboardApiService;

    public IndexModel(DashboardApiService dashboardApiService)
    {
        _dashboardApiService = dashboardApiService;
    }

    public DashboardStatsDto Stats { get; private set; } = new();
    public string? LoadError { get; private set; }

    public async Task<IActionResult> OnGetAsync(
        CancellationToken cancellationToken)
    {
        var (stats, isUnauthorized, error) =
            await _dashboardApiService.GetUserStatsAsync(cancellationToken);

        if (isUnauthorized)
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
            return RedirectToPage("/Auth/Login");
        }

        if (stats is null)
        {
            LoadError = error ?? "We could not load your dashboard.";
            return Page();
        }

        Stats = stats;
        return Page();
    }
}
