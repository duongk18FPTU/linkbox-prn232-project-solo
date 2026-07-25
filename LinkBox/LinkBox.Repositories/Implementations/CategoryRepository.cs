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

    public async Task<List<Category>> GetAllAsync() => await _categoryDAO.GetAllAsync();
    public async Task<Category?> GetByIdAsync(int id) => await _categoryDAO.GetByIdAsync(id);
    public async Task<Category?> GetByIdWithLinksAsync(int id) => await _categoryDAO.GetByIdWithLinksAsync(id);
    public async Task<List<CategoryWithCount>> GetByUserIdWithCountAsync(int userId) =>
        await _categoryDAO.GetByUserIdWithCountAsync(userId);
    public async Task<bool> ExistsByNameAsync(int userId, string name, int? excludeId = null) =>
        await _categoryDAO.ExistsByNameAsync(userId, name, excludeId);
    public async Task NullifyLinksAsync(int categoryId) => await _categoryDAO.NullifyLinksAsync(categoryId);
    public async Task<Category> CreateAsync(Category category) => await _categoryDAO.CreateAsync(category);
    public async Task UpdateAsync(Category category) => await _categoryDAO.UpdateAsync(category);
    public async Task DeleteAsync(Category category) => await _categoryDAO.DeleteAsync(category);
}
