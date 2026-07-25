using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;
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
    public async Task<Link?> GetPublicByIdWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        await _linkDAO.GetPublicByIdWithDetailsAsync(id, cancellationToken);
    public async Task<Link?> GetOwnedByIdWithDetailsAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default) =>
        await _linkDAO.GetOwnedByIdWithDetailsAsync(id, userId, cancellationToken);
    public async Task<Link?> GetAccessibleForEmbedAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default) =>
        await _linkDAO.GetAccessibleForEmbedAsync(id, userId, cancellationToken);
    public async Task<PagedResponse<Link>> GetPublicEmbedPageAsync(
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default) =>
        await _linkDAO.GetPublicEmbedPageAsync(pageIndex, pageSize, cancellationToken);
    public async Task<bool> ExistsByUrlAsync(
        int userId,
        string url,
        int? excludeId = null,
        CancellationToken cancellationToken = default) =>
        await _linkDAO.ExistsByUrlAsync(userId, url, excludeId, cancellationToken);
    public async Task<PagedResponse<Link>> GetOwnedPageAsync(
        int userId,
        LinkFilterDto filter,
        CancellationToken cancellationToken = default) =>
        await _linkDAO.GetOwnedPageAsync(userId, filter, cancellationToken);
    public async Task<PagedResponse<Link>> GetPublicPageAsync(
        DiscoverFilterDto filter,
        CancellationToken cancellationToken = default) =>
        await _linkDAO.GetPublicPageAsync(filter, cancellationToken);
    public async Task<List<Link>> GetByUserIdAsync(int userId) => await _linkDAO.GetByUserIdAsync(userId);
    public async Task<List<Link>> GetPublicLinksAsync() => await _linkDAO.GetPublicLinksAsync();
    public async Task<List<Link>> SearchAsync(int userId, string? keyword, int? categoryId, Platform? platform)
        => await _linkDAO.SearchAsync(userId, keyword, categoryId, platform);
    public async Task<Link> CreateAsync(Link link) => await _linkDAO.CreateAsync(link);
    public async Task UpdateAsync(Link link) => await _linkDAO.UpdateAsync(link);
    public async Task DeleteAsync(Link link) => await _linkDAO.DeleteAsync(link);
}
