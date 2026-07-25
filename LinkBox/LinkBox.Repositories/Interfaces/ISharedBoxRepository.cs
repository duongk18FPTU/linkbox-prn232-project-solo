using LinkBox.BusinessObjects.Entities;

namespace LinkBox.Repositories.Interfaces;

public interface ISharedBoxRepository
{
    Task<List<SharedBox>> GetAllAsync();
    Task<SharedBox?> GetByIdAsync(int id);
    Task<SharedBox?> GetByIdWithDetailsAsync(int id);
    Task<List<SharedBox>> GetByOwnerIdAsync(int ownerId);
    Task<List<SharedBox>> GetByMemberUserIdAsync(int userId);
    Task<SharedBox> CreateAsync(SharedBox sharedBox);
    Task UpdateAsync(SharedBox sharedBox);
    Task DeleteAsync(SharedBox sharedBox);
}
