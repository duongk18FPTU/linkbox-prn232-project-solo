using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;

namespace LinkBox.Services.Interfaces;

public interface IDiscoverService
{
    Task<PagedResponse<DiscoverLinkDto>> GetPublicLinksAsync(
        DiscoverFilterDto filter,
        int currentUserId,
        CancellationToken cancellationToken = default);
    Task<DiscoverLinkDto> GetPublicLinkAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default);
    Task<LikeStatusDto> LikeAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default);
    Task<LikeStatusDto> UnlikeAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default);
    Task<LinkDetailDto> CloneAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default);
}
