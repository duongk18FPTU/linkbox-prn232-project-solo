using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;

namespace LinkBox.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly CategoryDAO _categoryDAO;

    public CategoryRepository(CategoryDAO categoryDAO)
    {
        _categoryDAO = categoryDAO;
    }

    public async Task<List<Category>> GetAllAsync() => await _categoryDAO.GetAllAsync();
    public async Task<Category?> GetByIdAsync(int id) => await _categoryDAO.GetByIdAsync(id);
    public async Task<List<Category>> GetByUserIdAsync(int userId) => await _categoryDAO.GetByUserIdAsync(userId);
    public async Task<Category> CreateAsync(Category category) => await _categoryDAO.CreateAsync(category);
    public async Task UpdateAsync(Category category) => await _categoryDAO.UpdateAsync(category);
    public async Task DeleteAsync(Category category) => await _categoryDAO.DeleteAsync(category);
}
