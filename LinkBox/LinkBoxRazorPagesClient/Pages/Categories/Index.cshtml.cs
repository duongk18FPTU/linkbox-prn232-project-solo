using LinkBox.BusinessObjects.DTOs.Category;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Categories;

[Authorize]
public class IndexModel : PageModel
{
    private readonly CategoryApiService _categoryApiService;

    public IndexModel(CategoryApiService categoryApiService)
    {
        _categoryApiService = categoryApiService;
    }

    public List<CategoryResponseDto> Categories { get; private set; } = new();
    public string? LoadError { get; private set; }

    [TempData] public string? SuccessMessage { get; set; }
    [TempData] public string? ErrorMessage { get; set; }

    // Properties for View rendering
    public CreateCategoryDto CreateInput { get; set; } = new();
    public UpdateCategoryDto EditInput { get; set; } = new();
    public int EditId { get; set; }
    public int DeleteId { get; set; }

    // ── Page load ──────────────────────────────────────────────

    public async Task<IActionResult> OnGetAsync()
    {
        var (data, isUnauthorized, error) = await _categoryApiService.GetCategoriesAsync();
        if (isUnauthorized)
            return await HandleUnauthorizedAsync();

        if (data != null)
            Categories = data;
        else
            LoadError = error ?? "Failed to load categories.";

        return Page();
    }

    // ── Create ─────────────────────────────────────────────────

    public async Task<IActionResult> OnPostCreateAsync([FromForm(Name = "CreateInput")] CreateCategoryDto createInput)
    {
        CreateInput = createInput;

        if (!ModelState.IsValid)
        {
            await ReloadAsync();
            return Page();
        }

        var (result, isUnauthorized, error) = await _categoryApiService.CreateCategoryAsync(createInput);
        if (isUnauthorized)
            return await HandleUnauthorizedAsync();

        if (result != null)
        {
            SuccessMessage = $"Category \"{result.Name}\" created successfully.";
        }
        else
        {
            ErrorMessage = error ?? "Failed to create category.";
        }

        return RedirectToPage();
    }

    // ── Edit ───────────────────────────────────────────────────

    public async Task<IActionResult> OnPostEditAsync(
        [FromForm(Name = "EditId")] int editId,
        [FromForm(Name = "EditInput")] UpdateCategoryDto editInput)
    {
        EditId = editId;
        EditInput = editInput;

        if (!ModelState.IsValid)
        {
            await ReloadAsync();
            return Page();
        }

        var (result, isUnauthorized, error) = await _categoryApiService.UpdateCategoryAsync(editId, editInput);
        if (isUnauthorized)
            return await HandleUnauthorizedAsync();

        if (result != null)
        {
            SuccessMessage = $"Category \"{result.Name}\" updated successfully.";
        }
        else
        {
            ErrorMessage = error ?? "Failed to update category.";
        }

        return RedirectToPage();
    }

    // ── Delete ─────────────────────────────────────────────────

    public async Task<IActionResult> OnPostDeleteAsync([FromForm(Name = "DeleteId")] int deleteId)
    {
        DeleteId = deleteId;

        var (success, isUnauthorized, error) = await _categoryApiService.DeleteCategoryAsync(deleteId);
        if (isUnauthorized)
            return await HandleUnauthorizedAsync();

        if (success)
        {
            SuccessMessage = "Category deleted. Your links have been preserved.";
        }
        else
        {
            ErrorMessage = error ?? "Failed to delete category.";
        }

        return RedirectToPage();
    }

    // ── Private helpers ────────────────────────────────────────

    private async Task ReloadAsync()
    {
        var (data, _, _) = await _categoryApiService.GetCategoriesAsync();
        Categories = data ?? new();
    }

    /// <summary>
    /// Signs out the expired cookie session and redirects the user to Login page with a clear message.
    /// </summary>
    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
        return RedirectToPage("/Auth/Login");
    }
}
