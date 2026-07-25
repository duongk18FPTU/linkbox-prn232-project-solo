using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.Entities;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class CategoryServiceTests
{
    private readonly ICategoryRepository _categoryRepo;
    private readonly CategoryService _categoryService;

    public CategoryServiceTests()
    {
        _categoryRepo = Substitute.For<ICategoryRepository>();
        _categoryService = new CategoryService(_categoryRepo);
    }

    [Fact]
    public async Task GetCategoryById_OtherUserCategory_ThrowsNotFoundException()
    {
        // Category belongs to User 1 (UserId = 1)
        var category = new Category { Id = 10, Name = "User 1 Category", UserId = 1 };
        _categoryRepo.GetByIdAsync(10).Returns(category);

        // User 2 tries to access it
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _categoryService.GetCategoryByIdAsync(10, userId: 2));
    }

    [Fact]
    public async Task CreateCategory_DuplicateName_ThrowsBadRequestException()
    {
        _categoryRepo.ExistsByNameAsync(1, "Existing Category", null).Returns(true);

        var dto = new CreateCategoryDto { Name = "Existing Category", Description = "Test" };

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _categoryService.CreateCategoryAsync(dto, userId: 1));
    }

    [Fact]
    public async Task DeleteCategory_NullifiesLinksBeforeDeletion()
    {
        var category = new Category { Id = 5, Name = "Category To Delete", UserId = 1 };
        _categoryRepo.GetByIdAsync(5).Returns(category);

        await _categoryService.DeleteCategoryAsync(5, userId: 1);

        // Verify NullifyLinksAsync was called to preserve links before removing category
        await _categoryRepo.Received(1).NullifyLinksAsync(5);
        await _categoryRepo.Received(1).DeleteAsync(category);
    }
}
