using System.Net;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Embed;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Discover;

[Authorize]
public class IndexModel : PageModel
{
    private const int CatalogPageSize = 12;
    private readonly DiscoverApiService _discoverApiService;
    private readonly EmbedApiService _embedApiService;

    public IndexModel(
        DiscoverApiService discoverApiService,
        EmbedApiService embedApiService)
    {
        _discoverApiService = discoverApiService;
        _embedApiService = embedApiService;
    }

    [BindProperty(SupportsGet = true)]
    public DiscoverFilterDto Filter { get; set; } = new();

    public PagedResponse<DiscoverLinkDto> Catalog { get; private set; } =
        new(new List<DiscoverLinkDto>(), 0, 1, CatalogPageSize);

    public string? LoadError { get; private set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Filter.SearchKeyword)
        || !string.IsNullOrWhiteSpace(Filter.Tag)
        || Filter.Platform.HasValue
        || !string.Equals(Filter.SortBy, "newest", StringComparison.OrdinalIgnoreCase);

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        Filter.PageIndex = Math.Max(1, Filter.PageIndex);
        Filter.PageSize = CatalogPageSize;

        var (catalog, isUnauthorized, _, error) =
            await _discoverApiService.GetLinksAsync(Filter, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (catalog is null)
        {
            LoadError = error ?? "We could not load public links.";
        }
        else
        {
            Catalog = catalog;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostLikeAsync(
        int id,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        if (id < 1)
        {
            ErrorMessage = "The selected link is invalid.";
            return RedirectBack(returnUrl);
        }

        var (status, isUnauthorized, statusCode, error) =
            await _discoverApiService.LikeAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (status is null)
        {
            ErrorMessage = GetActionError(statusCode, error);
        }
        else
        {
            SuccessMessage = "Link added to your likes.";
        }

        return RedirectBack(returnUrl);
    }

    public async Task<IActionResult> OnPostUnlikeAsync(
        int id,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        if (id < 1)
        {
            ErrorMessage = "The selected link is invalid.";
            return RedirectBack(returnUrl);
        }

        var (status, isUnauthorized, statusCode, error) =
            await _discoverApiService.UnlikeAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (status is null)
        {
            ErrorMessage = GetActionError(statusCode, error);
        }
        else
        {
            SuccessMessage = "Link removed from your likes.";
        }

        return RedirectBack(returnUrl);
    }

    public async Task<IActionResult> OnPostCloneAsync(
        int id,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        if (id < 1)
        {
            ErrorMessage = "The selected link is invalid.";
            return RedirectBack(returnUrl);
        }

        var (clone, isUnauthorized, statusCode, error) =
            await _discoverApiService.CloneAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (clone is null)
        {
            ErrorMessage = GetActionError(statusCode, error);
        }
        else
        {
            SuccessMessage = $"\"{clone.Title}\" was copied to My Links as Private.";
        }

        return RedirectBack(returnUrl);
    }

    public async Task<IActionResult> OnGetEmbedAsync(
        int id,
        CancellationToken cancellationToken)
    {
        if (id < 1)
        {
            return new JsonResult(ApiResponse<object>.ErrorResponse("The selected link is invalid."))
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        var (preview, isUnauthorized, statusCode, error) =
            await _embedApiService.GetPreviewAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return new JsonResult(ApiResponse<object>.ErrorResponse("Your session has expired."))
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }

        if (preview is null)
        {
            return new JsonResult(ApiResponse<object>.ErrorResponse(
                error ?? "We could not load this preview."))
            {
                StatusCode = statusCode.HasValue
                    ? (int)statusCode.Value
                    : StatusCodes.Status502BadGateway
            };
        }

        return new JsonResult(ApiResponse<LinkEmbedPreviewDto>.SuccessResponse(
            preview,
            "Embed preview retrieved successfully."));
    }

    public Dictionary<string, string> GetPageRoute(int pageIndex)
    {
        var route = new Dictionary<string, string>
        {
            ["Filter.PageIndex"] = pageIndex.ToString(),
            ["Filter.PageSize"] = CatalogPageSize.ToString(),
            ["Filter.SortBy"] = Filter.SortBy ?? "newest"
        };

        AddRouteValue(route, "Filter.SearchKeyword", Filter.SearchKeyword);
        AddRouteValue(route, "Filter.Tag", Filter.Tag);

        if (Filter.Platform.HasValue)
        {
            route["Filter.Platform"] = Filter.Platform.Value.ToString();
        }

        return route;
    }

    public static string GetDisplayHost(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            ? uri.Host
            : url;
    }

    public static string GetPlatformMark(string platformName) =>
        platformName switch
        {
            "YouTube" => "YT",
            "TikTok" => "TT",
            "Facebook" => "FB",
            "Instagram" => "IG",
            "GitHub" => "GH",
            _ => "WEB"
        };

    private IActionResult RedirectBack(string? returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToPage("/Discover/Index");
    }

    private static string GetActionError(HttpStatusCode? statusCode, string? error)
    {
        return statusCode == HttpStatusCode.NotFound
            ? "This public link is no longer available."
            : error ?? "We could not complete this action.";
    }

    private static void AddRouteValue(
        IDictionary<string, string> route,
        string key,
        string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            route[key] = value.Trim();
        }
    }

    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
        return RedirectToPage("/Auth/Login");
    }
}
