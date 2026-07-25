using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class LinkRepository : ILinkRepository
{
    private readonly LinkDAO _linkDAO;

    public LinkRepository(LinkDAO linkDAO)
    {
        _linkDAO = linkDAO;
    }

    public async Task<List<Link>> GetAllAsync() => await _linkDAO.GetAllAsync();
    public async Task<Link?> GetByIdAsync(int id) => await _linkDAO.GetByIdAsync(id);
    public async Task<Link?> GetByIdWithDetailsAsync(int id) => await _linkDAO.GetByIdWithDetailsAsync(id);
    public async Task<List<Link>> GetByUserIdAsync(int userId) => await _linkDAO.GetByUserIdAsync(userId);
    public async Task<List<Link>> GetPublicLinksAsync() => await _linkDAO.GetPublicLinksAsync();
    public async Task<List<Link>> SearchAsync(int userId, string? keyword, int? categoryId, Platform? platform)
        => await _linkDAO.SearchAsync(userId, keyword, categoryId, platform);
    public async Task<Link> CreateAsync(Link link) => await _linkDAO.CreateAsync(link);
    public async Task UpdateAsync(Link link) => await _linkDAO.UpdateAsync(link);
    public async Task DeleteAsync(Link link) => await _linkDAO.DeleteAsync(link);
}
