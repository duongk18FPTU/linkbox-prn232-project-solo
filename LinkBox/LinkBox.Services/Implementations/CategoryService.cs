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

    public async Task<List<CategoryResponseDto>> GetUserCategoriesAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetByUserIdWithCountAsync(
            userId,
            cancellationToken);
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

    public async Task<CategoryResponseDto> GetCategoryByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetOwnedByIdAsync(
                id,
                userId,
                cancellationToken)
            ?? throw new NotFoundException($"Category with id {id} was not found.");

        return MapToResponse(category, 0);
    }

    public async Task<CategoryResponseDto> CreateCategoryAsync(
        CreateCategoryDto dto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var trimmedName = NormalizeName(dto.Name);
        var exists = await _categoryRepository.ExistsByNameAsync(
            userId,
            trimmedName,
            cancellationToken: cancellationToken);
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

    public async Task<CategoryResponseDto> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto dto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetOwnedByIdAsync(
                id,
                userId,
                cancellationToken)
            ?? throw new NotFoundException($"Category with id {id} was not found.");

        var trimmedName = NormalizeName(dto.Name);

        // Only check duplicate when name is actually changing
        var nameChanged = !string.Equals(category.Name, trimmedName, StringComparison.OrdinalIgnoreCase);
        if (nameChanged)
        {
            var exists = await _categoryRepository.ExistsByNameAsync(
                userId,
                trimmedName,
                excludeId: id,
                cancellationToken);
            if (exists)
                throw new BadRequestException($"A category named \"{trimmedName}\" already exists.");
        }

        category.Name = trimmedName;
        category.Description = dto.Description?.Trim();
        category.UpdatedAt = DateTime.UtcNow;

        await _categoryRepository.UpdateAsync(category);
        return MapToResponse(category, 0);
    }

    public async Task DeleteCategoryAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetOwnedByIdAsync(
                id,
                userId,
                cancellationToken)
            ?? throw new NotFoundException($"Category with id {id} was not found.");

        await _categoryRepository.NullifyOwnedLinksAsync(
            id,
            userId,
            cancellationToken);

        await _categoryRepository.DeleteAsync(category);
    }

    private static string NormalizeName(string value)
    {
        var normalized = value.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new BadRequestException("Category name is required.");
        }

        return normalized;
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
