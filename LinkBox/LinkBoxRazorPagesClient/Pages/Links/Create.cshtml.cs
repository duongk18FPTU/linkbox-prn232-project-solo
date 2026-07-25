using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBoxRazorPagesClient.Models;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Links;

[Authorize]
public class CreateModel : PageModel
{
    private readonly LinkApiService _linkApiService;
    private readonly CategoryApiService _categoryApiService;
    private readonly BookmarkletApiService _bookmarkletApiService;

    public CreateModel(
        LinkApiService linkApiService,
        CategoryApiService categoryApiService,
        BookmarkletApiService bookmarkletApiService)
    {
        _linkApiService = linkApiService;
        _categoryApiService = categoryApiService;
        _bookmarkletApiService = bookmarkletApiService;
    }

    [BindProperty]
    public LinkFormInput Input { get; set; } = new();

    public List<CategoryResponseDto> Categories { get; private set; } = new();
    public string? ApiError { get; private set; }
    public string? CategoryLoadError { get; private set; }
    public string? CapturedUrlError { get; private set; }
    public string? CapturedPlatformName { get; private set; }
    public bool IsCapturedUrlAlreadySaved { get; private set; }

    public async Task<IActionResult> OnGetAsync(
        string? url,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(url))
        {
            var capturedUrl = url.Trim();
            if (capturedUrl.Length > 2048)
            {
                CapturedUrlError = "Captured URL must not exceed 2048 characters.";
            }
            else
            {
                var (capture, isUnauthorized, error) =
                    await _bookmarkletApiService.PrepareCaptureAsync(
                        capturedUrl,
                        cancellationToken);

                if (isUnauthorized)
                {
                    return await HandleUnauthorizedAsync();
                }

                if (capture is null)
                {
                    CapturedUrlError = error ??
                        "The captured URL is not a valid http or https address.";
                }
                else
                {
                    Input.Url = capture.Url;
                    CapturedPlatformName = capture.PlatformName;
                    IsCapturedUrlAlreadySaved = capture.IsAlreadySaved;
                }
            }
        }

        return await LoadCategoriesOrPageAsync();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        var dto = new LinkCreateDto
        {
            Url = Input.Url,
            Title = Input.Title,
            Note = Input.Note,
            Visibility = Input.Visibility,
            CategoryId = Input.CategoryId,
            Tags = Input.ParseTags()
        };

        var (created, isUnauthorized, error) =
            await _linkApiService.CreateLinkAsync(dto, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (created is null)
        {
            ApiError = error ?? "We could not save the link.";
            await LoadCategoriesAsync();
            return Page();
        }

        TempData["SuccessMessage"] = $"\"{created.Title}\" was added to My Links.";
        return RedirectToPage("/Links/Index");
    }

    private async Task<IActionResult> LoadCategoriesOrPageAsync()
    {
        var isUnauthorized = await LoadCategoriesAsync();
        return isUnauthorized
            ? await HandleUnauthorizedAsync()
            : Page();
    }

    private async Task<bool> LoadCategoriesAsync()
    {
        try
        {
            var (categories, isUnauthorized, error) =
                await _categoryApiService.GetCategoriesAsync();

            Categories = categories ?? new();
            CategoryLoadError = categories is null
                ? error ?? "Categories are unavailable."
                : null;
            return isUnauthorized;
        }
        catch (HttpRequestException)
        {
            Categories = new();
            CategoryLoadError = "Categories are unavailable.";
            return false;
        }
    }

    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";

        var returnUrl = HttpMethods.IsGet(Request.Method)
            ? $"{Request.PathBase}{Request.Path}{Request.QueryString}"
            : Url.Page("/Links/Create", values: new { url = Input.Url })
                ?? "/MyLinks/Create";

        return RedirectToPage("/Auth/Login", new { returnUrl });
    }
}
