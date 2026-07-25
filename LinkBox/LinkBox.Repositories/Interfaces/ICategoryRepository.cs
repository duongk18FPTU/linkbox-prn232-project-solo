using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;

namespace LinkBox.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category?> GetByIdWithLinksAsync(int id);
    Task<List<CategoryWithCount>> GetByUserIdWithCountAsync(int userId);
    Task<bool> ExistsByNameAsync(int userId, string name, int? excludeId = null);
    Task NullifyLinksAsync(int categoryId);
    Task<Category> CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}
