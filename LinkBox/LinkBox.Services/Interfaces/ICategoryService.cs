using LinkBox.BusinessObjects.DTOs.Category;

namespace LinkBox.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetUserCategoriesAsync(int userId);
    Task<CategoryResponseDto> GetCategoryByIdAsync(int id, int userId);
    Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto, int userId);
    Task<CategoryResponseDto> UpdateCategoryAsync(int id, UpdateCategoryDto dto, int userId);
    Task DeleteCategoryAsync(int id, int userId);
}
