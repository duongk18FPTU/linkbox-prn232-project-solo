using LinkBox.BusinessObjects.DTOs.Category;

namespace LinkBox.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetUserCategoriesAsync(
        int userId,
        CancellationToken cancellationToken = default);
    Task<CategoryResponseDto> GetCategoryByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
    Task<CategoryResponseDto> CreateCategoryAsync(
        CreateCategoryDto dto,
        int userId,
        CancellationToken cancellationToken = default);
    Task<CategoryResponseDto> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto dto,
        int userId,
        CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
}
