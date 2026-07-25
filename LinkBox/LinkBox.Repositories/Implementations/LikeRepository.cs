using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class LikeRepository : ILikeRepository
{
    private readonly LikeDAO _likeDAO;

    public LikeRepository(LikeDAO likeDAO)
    {
        _likeDAO = likeDAO;
    }

    public async Task<Like?> GetByUserAndLinkAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
        => await _likeDAO.GetByUserAndLinkAsync(userId, linkId, cancellationToken);
    public async Task<int> CountByLinkIdAsync(
        int linkId,
        CancellationToken cancellationToken = default)
        => await _likeDAO.CountByLinkIdAsync(linkId, cancellationToken);
    public async Task<bool> IsLikedByUserAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
        => await _likeDAO.IsLikedByUserAsync(userId, linkId, cancellationToken);
    public async Task AddIfMissingAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
        => await _likeDAO.AddIfMissingAsync(userId, linkId, cancellationToken);
    public async Task RemoveIfPresentAsync(
        int userId,
        int linkId,
        CancellationToken cancellationToken = default)
        => await _likeDAO.RemoveIfPresentAsync(userId, linkId, cancellationToken);
    public async Task<Like> CreateAsync(Like like) => await _likeDAO.CreateAsync(like);
    public async Task DeleteAsync(Like like) => await _likeDAO.DeleteAsync(like);
}
