using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class CategoryRepository : ICategoryRepository
{
    private readonly CategoryDAO _categoryDAO;

    public CategoryRepository(CategoryDAO categoryDAO)
    {
        _categoryDAO = categoryDAO;
    }

    public Task<Category?> GetOwnedByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default) =>
        _categoryDAO.GetOwnedByIdAsync(id, userId, cancellationToken);

    public Task<List<CategoryWithCount>> GetByUserIdWithCountAsync(
        int userId,
        CancellationToken cancellationToken = default) =>
        _categoryDAO.GetByUserIdWithCountAsync(userId, cancellationToken);

    public Task<bool> ExistsByNameAsync(
        int userId,
        string name,
        int? excludeId = null,
        CancellationToken cancellationToken = default) =>
        _categoryDAO.ExistsByNameAsync(
            userId,
            name,
            excludeId,
            cancellationToken);

    public Task NullifyOwnedLinksAsync(
        int categoryId,
        int userId,
        CancellationToken cancellationToken = default) =>
        _categoryDAO.NullifyOwnedLinksAsync(
            categoryId,
            userId,
            cancellationToken);

    public async Task<Category> CreateAsync(Category category) => await _categoryDAO.CreateAsync(category);
    public async Task UpdateAsync(Category category) => await _categoryDAO.UpdateAsync(category);
    public async Task DeleteAsync(Category category) => await _categoryDAO.DeleteAsync(category);
}
