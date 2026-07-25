using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.Repositories.Interfaces;

public interface ILinkRepository
{
    Task<List<Link>> GetAllAsync();
    Task<Link?> GetByIdAsync(int id);
    Task<Link?> GetByIdWithDetailsAsync(int id);
    Task<Link?> GetPublicByIdWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);
    Task<Link?> GetOwnedByIdWithDetailsAsync(int id, int userId, CancellationToken cancellationToken = default);
    Task<Link?> GetAccessibleForEmbedAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
    Task<PagedResponse<Link>> GetPublicEmbedPageAsync(
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByUrlAsync(
        int userId,
        string url,
        int? excludeId = null,
        CancellationToken cancellationToken = default);
    Task<PagedResponse<Link>> GetOwnedPageAsync(
        int userId,
        LinkFilterDto filter,
        CancellationToken cancellationToken = default);
    Task<PagedResponse<Link>> GetPublicPageAsync(
        DiscoverFilterDto filter,
        CancellationToken cancellationToken = default);
    Task<List<Link>> GetByUserIdAsync(int userId);
    Task<List<Link>> GetPublicLinksAsync();
    Task<List<Link>> SearchAsync(int userId, string? keyword, int? categoryId, Platform? platform);
    Task<Link> CreateAsync(Link link);
    Task UpdateAsync(Link link);
    Task DeleteAsync(Link link);
}
