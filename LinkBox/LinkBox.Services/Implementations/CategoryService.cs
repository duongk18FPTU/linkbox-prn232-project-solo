using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.Entities;
using LinkBox.Repositories;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryDto>> GetUserCategoriesAsync(int userId)
    {
        var categories = await _categoryRepository.GetByUserIdAsync(userId);
        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            LinkCount = c.Links?.Count ?? 0,
            CreatedAt = c.CreatedAt
        }).ToList();
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null || category.UserId != userId) return null;

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt
        };
    }

    public async Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto, int userId)
    {
        var category = new Category
        {
            Name = categoryDto.Name,
            Description = categoryDto.Description,
            UserId = userId
        };

        var created = await _categoryRepository.CreateAsync(category);
        return new CategoryDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            CreatedAt = created.CreatedAt
        };
    }

    public async Task<bool> UpdateCategoryAsync(int id, CategoryDto categoryDto, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null || category.UserId != userId) return false;

        category.Name = categoryDto.Name;
        category.Description = categoryDto.Description;

        await _categoryRepository.UpdateAsync(category);
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int id, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null || category.UserId != userId) return false;

        await _categoryRepository.DeleteAsync(category);
        return true;
    }
}
