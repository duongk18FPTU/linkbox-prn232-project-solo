using LinkBox.BusinessObjects.DTOs.Common;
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
    private readonly EmbedApiService _embedApiService;

    public IndexModel(EmbedApiService embedApiService)
    {
        _embedApiService = embedApiService;
    }

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    public PagedResponse<EmbedCatalogItemDto> Catalog { get; private set; } =
        new(new List<EmbedCatalogItemDto>(), 0, 1, CatalogPageSize);

    public string? LoadError { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        PageIndex = Math.Max(1, PageIndex);
        var (catalog, isUnauthorized, _, error) =
            await _embedApiService.GetPublicCatalogAsync(
                PageIndex,
                CatalogPageSize,
                cancellationToken);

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

    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
        return RedirectToPage("/Auth/Login");
    }
}
