using LinkBox.BusinessObjects.Entities;

namespace LinkBox.Repositories.Interfaces;

public interface ILikeRepository
{
    Task<Like?> GetByUserAndLinkAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default);
    Task<int> CountByLinkIdAsync(
        int linkId,
        CancellationToken cancellationToken = default);
    Task<bool> IsLikedByUserAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default);
    Task AddIfMissingAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default);
    Task RemoveIfPresentAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default);
    Task<Like> CreateAsync(Like like);
    Task DeleteAsync(Like like);
}
