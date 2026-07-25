using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.SharedBoxes;

[Authorize]
public class IndexModel : PageModel
{
    private readonly SharedBoxApiService _sharedBoxApiService;

    public IndexModel(SharedBoxApiService sharedBoxApiService)
    {
        _sharedBoxApiService = sharedBoxApiService;
    }

    [BindProperty(SupportsGet = true)]
    public SharedBoxFilterDto Filter { get; set; } = new();

    [BindProperty]
    public SharedBoxCreateDto CreateInput { get; set; } = new();

    public PagedResponse<SharedBoxSummaryDto> SharedBoxes { get; private set; } =
        new(new List<SharedBoxSummaryDto>(), 0, 1, 12);

    public string? LoadError { get; private set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadAsync(cancellationToken);
        if (ViewData["Unauthorized"] as bool? == true)
        {
            return await HandleUnauthorizedAsync();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync(
        [FromForm(Name = "CreateInput")] SharedBoxCreateDto createInput,
        CancellationToken cancellationToken)
    {
        CreateInput = createInput;
        if (!ModelState.IsValid)
        {
            await LoadAsync(cancellationToken);
            return Page();
        }

        var (created, isUnauthorized, _, error) =
            await _sharedBoxApiService.CreateSharedBoxAsync(
                createInput,
                cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (created is null)
        {
            ModelState.AddModelError(
                string.Empty,
                error ?? "We could not create the shared box.");
            await LoadAsync(cancellationToken);
            return Page();
        }

        SuccessMessage = $"Shared box \"{created.Name}\" created.";
        return RedirectToPage("Details", new { id = created.Id });
    }

    public Dictionary<string, string> GetPageRoute(int pageIndex)
    {
        var route = new Dictionary<string, string>
        {
            ["Filter.PageIndex"] = pageIndex.ToString(),
            ["Filter.PageSize"] = "12",
            ["Filter.SortBy"] = Filter.SortBy ?? "updatedAt",
            ["Filter.IsDescending"] = Filter.IsDescending.ToString(),
            ["Filter.Scope"] = Filter.Scope
        };

        if (!string.IsNullOrWhiteSpace(Filter.SearchKeyword))
        {
            route["Filter.SearchKeyword"] = Filter.SearchKeyword.Trim();
        }

        return route;
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        Filter.PageSize = 12;
        if (Filter.Scope is not ("all" or "owned" or "joined"))
        {
            Filter.Scope = "all";
        }

        var (boxes, isUnauthorized, _, error) =
            await _sharedBoxApiService.GetSharedBoxesAsync(
                Filter,
                cancellationToken);
        if (isUnauthorized)
        {
            ViewData["Unauthorized"] = true;
            return;
        }

        if (boxes is null)
        {
            LoadError = error ?? "We could not load your shared boxes.";
            return;
        }

        SharedBoxes = boxes;
    }

    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
        return RedirectToPage("/Auth/Login");
    }
}
