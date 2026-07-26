using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;

namespace LinkBox.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<Category?> GetOwnedByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
    Task<List<CategoryWithCount>> GetByUserIdWithCountAsync(
        int userId,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(
        int userId,
        string name,
        int? excludeId = null,
        CancellationToken cancellationToken = default);
    Task NullifyOwnedLinksAsync(
        int categoryId,
        int userId,
        CancellationToken cancellationToken = default);
    Task<Category> CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}
