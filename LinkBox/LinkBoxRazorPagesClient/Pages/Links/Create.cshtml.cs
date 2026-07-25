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

    public CreateModel(
        LinkApiService linkApiService,
        CategoryApiService categoryApiService)
    {
        _linkApiService = linkApiService;
        _categoryApiService = categoryApiService;
    }

    [BindProperty]
    public LinkFormInput Input { get; set; } = new();

    public List<CategoryResponseDto> Categories { get; private set; } = new();
    public string? ApiError { get; private set; }
    public string? CategoryLoadError { get; private set; }

    public async Task<IActionResult> OnGetAsync(string? url)
    {
        if (!string.IsNullOrWhiteSpace(url))
        {
            Input.Url = url.Trim();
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
        return RedirectToPage("/Auth/Login");
    }
}
