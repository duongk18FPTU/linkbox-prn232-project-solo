using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Embed;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Enums;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Links;

[Authorize]
public class IndexModel : PageModel
{
    private readonly LinkApiService _linkApiService;
    private readonly CategoryApiService _categoryApiService;
    private readonly EmbedApiService _embedApiService;

    public IndexModel(
        LinkApiService linkApiService,
        CategoryApiService categoryApiService,
        EmbedApiService embedApiService)
    {
        _linkApiService = linkApiService;
        _categoryApiService = categoryApiService;
        _embedApiService = embedApiService;
    }

    [BindProperty(SupportsGet = true)]
    public LinkFilterDto Filter { get; set; } = new();

    [BindProperty]
    public int DeleteId { get; set; }

    public PagedResponse<LinkListItemDto> Links { get; private set; } =
        new(new List<LinkListItemDto>(), 0, 1, 12);

    public List<CategoryResponseDto> Categories { get; private set; } = new();
    public string? LoadError { get; private set; }
    public string? FilterOptionsError { get; private set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Filter.SearchKeyword)
        || Filter.CategoryId.HasValue
        || !string.IsNullOrWhiteSpace(Filter.Tag)
        || Filter.Platform.HasValue
        || Filter.Visibility.HasValue;

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        Filter.PageSize = 12;

        var (links, linksUnauthorized, linksError) =
            await _linkApiService.GetLinksAsync(Filter, cancellationToken);

        if (linksUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (links is null)
        {
            LoadError = linksError ?? "We could not load your links.";
        }
        else
        {
            Links = links;
        }

        try
        {
            var (categories, categoriesUnauthorized, categoriesError) =
                await _categoryApiService.GetCategoriesAsync();

            if (categoriesUnauthorized)
            {
                return await HandleUnauthorizedAsync();
            }

            Categories = categories ?? new();
            FilterOptionsError = categories is null
                ? categoriesError ?? "Category filters are unavailable."
                : null;
        }
        catch (HttpRequestException)
        {
            FilterOptionsError = "Category filters are unavailable.";
        }

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(CancellationToken cancellationToken)
    {
        if (DeleteId < 1)
        {
            ErrorMessage = "The selected link is invalid.";
            return RedirectToPage();
        }

        var (success, isUnauthorized, error) =
            await _linkApiService.DeleteLinkAsync(DeleteId, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (success)
        {
            SuccessMessage = "Link deleted.";
        }
        else
        {
            ErrorMessage = error ?? "We could not delete the link.";
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostVisibilityAsync(
        int id,
        Visibility visibility,
        CancellationToken cancellationToken)
    {
        if (id < 1 || !Enum.IsDefined(visibility))
        {
            ErrorMessage = "The visibility request is invalid.";
            return RedirectToPage();
        }

        var (updated, isUnauthorized, error) =
            await _linkApiService.UpdateVisibilityAsync(
                id,
                new LinkVisibilityUpdateDto { Visibility = visibility },
                cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (updated is null)
        {
            ErrorMessage = error ?? "We could not update link visibility.";
        }
        else
        {
            SuccessMessage = updated.Visibility == Visibility.Public
                ? $"\"{updated.Title}\" is now visible in Discover."
                : $"\"{updated.Title}\" is now private.";
        }

        return RedirectToPage();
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
            ["Filter.PageSize"] = "12",
            ["Filter.SortBy"] = Filter.SortBy ?? "createdAt",
            ["Filter.IsDescending"] = Filter.IsDescending.ToString()
        };

        AddRouteValue(route, "Filter.SearchKeyword", Filter.SearchKeyword);
        AddRouteValue(route, "Filter.Tag", Filter.Tag);

        if (Filter.CategoryId.HasValue)
        {
            route["Filter.CategoryId"] = Filter.CategoryId.Value.ToString();
        }

        if (Filter.Platform.HasValue)
        {
            route["Filter.Platform"] = Filter.Platform.Value.ToString();
        }

        if (Filter.Visibility.HasValue)
        {
            route["Filter.Visibility"] = Filter.Visibility.Value.ToString();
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

    private static void AddRouteValue(
        IDictionary<string, string> route,
        string key,
        string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            route[key] = value;
        }
    }

    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
        return RedirectToPage("/Auth/Login");
    }
}
