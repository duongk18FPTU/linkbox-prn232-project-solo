using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class SharedBoxRepository : ISharedBoxRepository
{
    private readonly SharedBoxDAO _sharedBoxDAO;

    public SharedBoxRepository(SharedBoxDAO sharedBoxDAO)
    {
        _sharedBoxDAO = sharedBoxDAO;
    }

    public async Task<List<SharedBox>> GetAllAsync() => await _sharedBoxDAO.GetAllAsync();
    public async Task<SharedBox?> GetByIdAsync(int id) => await _sharedBoxDAO.GetByIdAsync(id);
    public async Task<SharedBox?> GetByIdWithDetailsAsync(int id) => await _sharedBoxDAO.GetByIdWithDetailsAsync(id);
    public async Task<List<SharedBox>> GetByOwnerIdAsync(int ownerId) => await _sharedBoxDAO.GetByOwnerIdAsync(ownerId);
    public async Task<List<SharedBox>> GetByMemberUserIdAsync(int userId) => await _sharedBoxDAO.GetByMemberUserIdAsync(userId);
    public async Task<SharedBox> CreateAsync(SharedBox sharedBox) => await _sharedBoxDAO.CreateAsync(sharedBox);
    public async Task UpdateAsync(SharedBox sharedBox) => await _sharedBoxDAO.UpdateAsync(sharedBox);
    public async Task DeleteAsync(SharedBox sharedBox) => await _sharedBoxDAO.DeleteAsync(sharedBox);
}
