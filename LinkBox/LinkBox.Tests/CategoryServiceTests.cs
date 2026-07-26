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
        _categoryRepo.GetOwnedByIdAsync(
                10,
                2,
                Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _categoryService.GetCategoryByIdAsync(10, userId: 2));

        await _categoryRepo.Received(1).GetOwnedByIdAsync(
            10,
            2,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateCategory_DuplicateName_ThrowsBadRequestException()
    {
        _categoryRepo.ExistsByNameAsync(
                1,
                "Existing Category",
                null,
                Arg.Any<CancellationToken>())
            .Returns(true);

        var dto = new CreateCategoryDto { Name = "Existing Category", Description = "Test" };

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _categoryService.CreateCategoryAsync(dto, userId: 1));
    }

    [Fact]
    public async Task DeleteCategory_NullifiesLinksBeforeDeletion()
    {
        var category = new Category { Id = 5, Name = "Category To Delete", UserId = 1 };
        _categoryRepo.GetOwnedByIdAsync(
                5,
                1,
                Arg.Any<CancellationToken>())
            .Returns(category);

        await _categoryService.DeleteCategoryAsync(5, userId: 1);

        await _categoryRepo.Received(1).NullifyOwnedLinksAsync(
            5,
            1,
            Arg.Any<CancellationToken>());
        await _categoryRepo.Received(1).DeleteAsync(category);
    }
}
