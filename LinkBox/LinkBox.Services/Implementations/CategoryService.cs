using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryResponseDto>> GetUserCategoriesAsync(int userId)
    {
        var categories = await _categoryRepository.GetByUserIdWithCountAsync(userId);
        return categories.Select(c => new CategoryResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            LinkCount = c.LinkCount,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        }).ToList();
    }

    public async Task<CategoryResponseDto> GetCategoryByIdAsync(int id, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category with id {id} was not found.");

        if (category.UserId != userId)
            throw new NotFoundException($"Category with id {id} was not found.");

        return MapToResponse(category, 0);
    }

    public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto, int userId)
    {
        var trimmedName = dto.Name.Trim();
        var exists = await _categoryRepository.ExistsByNameAsync(userId, trimmedName);
        if (exists)
            throw new BadRequestException($"A category named \"{trimmedName}\" already exists.");

        var category = new Category
        {
            Name = trimmedName,
            Description = dto.Description?.Trim(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _categoryRepository.CreateAsync(category);
        return MapToResponse(created, 0);
    }

    public async Task<CategoryResponseDto> UpdateCategoryAsync(int id, UpdateCategoryDto dto, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category with id {id} was not found.");

        if (category.UserId != userId)
            throw new NotFoundException($"Category with id {id} was not found.");

        var trimmedName = dto.Name.Trim();

        // Only check duplicate when name is actually changing
        var nameChanged = !string.Equals(category.Name, trimmedName, StringComparison.OrdinalIgnoreCase);
        if (nameChanged)
        {
            var exists = await _categoryRepository.ExistsByNameAsync(userId, trimmedName, excludeId: id);
            if (exists)
                throw new BadRequestException($"A category named \"{trimmedName}\" already exists.");
        }

        category.Name = trimmedName;
        category.Description = dto.Description?.Trim();
        category.UpdatedAt = DateTime.UtcNow;

        await _categoryRepository.UpdateAsync(category);
        return MapToResponse(category, 0);
    }

    public async Task DeleteCategoryAsync(int id, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category with id {id} was not found.");

        if (category.UserId != userId)
            throw new NotFoundException($"Category with id {id} was not found.");

        // Null out CategoryId on all associated links before deleting
        // (EF config is ClientSetNull, so we must do it explicitly)
        await _categoryRepository.NullifyLinksAsync(id);

        await _categoryRepository.DeleteAsync(category);
    }

    private static CategoryResponseDto MapToResponse(Category c, int linkCount) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Description = c.Description,
        LinkCount = linkCount,
        CreatedAt = c.CreatedAt,
        UpdatedAt = c.UpdatedAt
    };
}
