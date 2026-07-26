using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// CRUD for user-owned Categories. All endpoints require authentication.
/// Users can only read/modify their own categories.
/// </summary>
[Authorize]
public class CategoryController : BaseApiController
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Returns all categories belonging to the authenticated user.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCategories(
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetUserCategoriesAsync(
            CurrentUserId,
            cancellationToken);
        return OkResponse(categories, "Categories retrieved successfully.");
    }

    /// <summary>
    /// Returns a single category by id. Returns 404 if it does not belong to the user.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategory(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetCategoryByIdAsync(
            id,
            CurrentUserId,
            cancellationToken);
        return OkResponse(category, "Category retrieved successfully.");
    }

    /// <summary>
    /// Creates a new category for the authenticated user.
    /// Returns 400 if the category name is already taken by the user.
    /// </summary>
    [HttpPost]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> CreateCategory(
        [FromBody] CreateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        var created = await _categoryService.CreateCategoryAsync(
            dto,
            CurrentUserId,
            cancellationToken);
        return CreatedResponse(nameof(GetCategory), new { id = created.Id }, created, "Category created successfully.");
    }

    /// <summary>
    /// Updates an existing category. Returns 404 if not found or not owned by the user.
    /// Returns 400 if the new name duplicates another category of the user.
    /// </summary>
    [HttpPut("{id:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> UpdateCategory(
        int id,
        [FromBody] UpdateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _categoryService.UpdateCategoryAsync(
            id,
            dto,
            CurrentUserId,
            cancellationToken);
        return OkResponse(updated, "Category updated successfully.");
    }

    /// <summary>
    /// Deletes a category. Links associated with the category are preserved
    /// but their CategoryId is set to null. Returns 404 if not found or not owned.
    /// </summary>
    [HttpDelete("{id:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> DeleteCategory(
        int id,
        CancellationToken cancellationToken)
    {
        await _categoryService.DeleteCategoryAsync(
            id,
            CurrentUserId,
            cancellationToken);
        return OkResponse<object?>(null, "Category deleted. Associated links were preserved.");
    }
}
