using LinkBox.BusinessObjects.Entities;

namespace LinkBox.Repositories.Interfaces;

public interface ILikeRepository
{
    Task<Like?> GetByUserAndLinkAsync(int userId, int linkId);
    Task<int> CountByLinkIdAsync(int linkId);
    Task<bool> IsLikedByUserAsync(int userId, int linkId);
    Task<Like> CreateAsync(Like like);
    Task DeleteAsync(Like like);
}
