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
public class DetailsModel : PageModel
{
    private readonly DiscoverApiService _discoverApiService;
    private readonly EmbedApiService _embedApiService;

    public DetailsModel(
        DiscoverApiService discoverApiService,
        EmbedApiService embedApiService)
    {
        _discoverApiService = discoverApiService;
        _embedApiService = embedApiService;
    }

    public DiscoverLinkDto? PublicLink { get; private set; }
    public string? LoadError { get; private set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(
        int id,
        CancellationToken cancellationToken)
    {
        if (id < 1)
        {
            return NotFound();
        }

        var (link, isUnauthorized, statusCode, error) =
            await _discoverApiService.GetLinkAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (link is null)
        {
            if (statusCode == HttpStatusCode.NotFound)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
            }

            LoadError = statusCode == HttpStatusCode.NotFound
                ? "This public link is no longer available."
                : error ?? "We could not load this public link.";
        }
        else
        {
            PublicLink = link;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostLikeAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var (status, isUnauthorized, statusCode, error) =
            await _discoverApiService.LikeAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (status is null)
        {
            return HandleActionError(id, statusCode, error);
        }

        SuccessMessage = "Link added to your likes.";
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUnlikeAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var (status, isUnauthorized, statusCode, error) =
            await _discoverApiService.UnlikeAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (status is null)
        {
            return HandleActionError(id, statusCode, error);
        }

        SuccessMessage = "Link removed from your likes.";
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCloneAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var (clone, isUnauthorized, statusCode, error) =
            await _discoverApiService.CloneAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (clone is null)
        {
            return HandleActionError(id, statusCode, error);
        }

        SuccessMessage = $"\"{clone.Title}\" was copied to My Links as Private.";
        return RedirectToPage(new { id });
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

    private IActionResult HandleActionError(
        int id,
        HttpStatusCode? statusCode,
        string? error)
    {
        if (statusCode == HttpStatusCode.NotFound)
        {
            ErrorMessage = "This public link is no longer available.";
            return RedirectToPage("/Discover/Index");
        }

        ErrorMessage = error ?? "We could not complete this action.";
        return RedirectToPage(new { id });
    }

    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
        return RedirectToPage("/Auth/Login");
    }
}
