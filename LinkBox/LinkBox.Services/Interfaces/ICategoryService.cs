using LinkBox.BusinessObjects.DTOs.Category;

namespace LinkBox.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetUserCategoriesAsync(int userId);
    Task<CategoryDto?> GetCategoryByIdAsync(int id, int userId);
    Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto, int userId);
    Task<bool> UpdateCategoryAsync(int id, CategoryDto categoryDto, int userId);
    Task<bool> DeleteCategoryAsync(int id, int userId);
}
