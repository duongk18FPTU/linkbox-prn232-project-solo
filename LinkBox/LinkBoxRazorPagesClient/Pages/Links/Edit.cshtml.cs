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
public class EditModel : PageModel
{
    private readonly LinkApiService _linkApiService;
    private readonly CategoryApiService _categoryApiService;

    public EditModel(
        LinkApiService linkApiService,
        CategoryApiService categoryApiService)
    {
        _linkApiService = linkApiService;
        _categoryApiService = categoryApiService;
    }

    [BindProperty]
    public LinkFormInput Input { get; set; } = new();

    [BindProperty]
    public int LinkId { get; set; }

    public List<CategoryResponseDto> Categories { get; private set; } = new();
    public string? ApiError { get; private set; }
    public string? LoadError { get; private set; }
    public string? CategoryLoadError { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        LinkId = id;
        var (link, isUnauthorized, error) =
            await _linkApiService.GetLinkAsync(id, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (link is null)
        {
            LoadError = error ?? "The link was not found.";
            return Page();
        }

        Input = new LinkFormInput
        {
            Url = link.Url,
            Title = link.Title,
            Note = link.Note,
            Visibility = link.Visibility,
            CategoryId = link.CategoryId,
            TagsText = string.Join(", ", link.Tags)
        };

        var categoriesUnauthorized = await LoadCategoriesAsync();
        return categoriesUnauthorized
            ? await HandleUnauthorizedAsync()
            : Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        LinkId = id;

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        var dto = new LinkUpdateDto
        {
            Url = Input.Url,
            Title = Input.Title,
            Note = Input.Note,
            Visibility = Input.Visibility,
            CategoryId = Input.CategoryId,
            Tags = Input.ParseTags()
        };

        var (updated, isUnauthorized, error) =
            await _linkApiService.UpdateLinkAsync(id, dto, cancellationToken);

        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (updated is null)
        {
            ApiError = error ?? "We could not update the link.";
            await LoadCategoriesAsync();
            return Page();
        }

        TempData["SuccessMessage"] = $"\"{updated.Title}\" was updated.";
        return RedirectToPage("/Links/Index");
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
