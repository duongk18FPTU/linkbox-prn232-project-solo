using LinkBox.BusinessObjects.DTOs.Category;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages;

public class IndexModel : PageModel
{
    private readonly CategoryApiService _categoryApiService;

    public IndexModel(CategoryApiService categoryApiService)
    {
        _categoryApiService = categoryApiService;
    }

    public int TotalCategories { get; private set; }
    public bool IsAuthenticated => User.Identity?.IsAuthenticated == true;
    public string UserName => User.Identity?.Name ?? "User";

    public async Task OnGetAsync()
    {
        if (IsAuthenticated)
        {
            var (categories, _, _) = await _categoryApiService.GetCategoriesAsync();
            TotalCategories = categories?.Count ?? 0;
        }
    }
}
