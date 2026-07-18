using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;

namespace LinkBox.Repositories;

public class LikeRepository : ILikeRepository
{
    private readonly LikeDAO _likeDAO;

    public LikeRepository(LikeDAO likeDAO)
    {
        _likeDAO = likeDAO;
    }

    public async Task<Like?> GetByUserAndLinkAsync(int userId, int linkId)
        => await _likeDAO.GetByUserAndLinkAsync(userId, linkId);
    public async Task<int> CountByLinkIdAsync(int linkId) => await _likeDAO.CountByLinkIdAsync(linkId);
    public async Task<bool> IsLikedByUserAsync(int userId, int linkId)
        => await _likeDAO.IsLikedByUserAsync(userId, linkId);
    public async Task<Like> CreateAsync(Like like) => await _likeDAO.CreateAsync(like);
    public async Task DeleteAsync(Like like) => await _likeDAO.DeleteAsync(like);
}
