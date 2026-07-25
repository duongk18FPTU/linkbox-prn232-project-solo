using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class UserRepository : IUserRepository
{
    private readonly UserDAO _userDAO;

    public UserRepository(UserDAO userDAO)
    {
        _userDAO = userDAO;
    }

    public async Task<List<User>> GetAllAsync() => await _userDAO.GetAllAsync();
    public async Task<User?> GetByIdAsync(int id) => await _userDAO.GetByIdAsync(id);
    public async Task<User?> GetByEmailAsync(string email) => await _userDAO.GetByEmailAsync(email);
    public async Task<User?> GetByUsernameAsync(string username) => await _userDAO.GetByUsernameAsync(username);
    public async Task<User?> GetByUsernameOrEmailAsync(string identifier) => await _userDAO.GetByUsernameOrEmailAsync(identifier);
    public async Task<bool> EmailExistsAsync(string email) => await _userDAO.EmailExistsAsync(email);
    public async Task<bool> UsernameExistsAsync(string username) => await _userDAO.UsernameExistsAsync(username);
    public async Task<User> CreateAsync(User user) => await _userDAO.CreateAsync(user);
    public async Task UpdateAsync(User user) => await _userDAO.UpdateAsync(user);
    public async Task DeleteAsync(User user) => await _userDAO.DeleteAsync(user);
}
