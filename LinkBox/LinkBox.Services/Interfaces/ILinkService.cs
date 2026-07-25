using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Link;

namespace LinkBox.Services.Interfaces;

public interface ILinkService
{
    Task<PagedResponse<LinkListItemDto>> GetUserLinksAsync(
        int userId,
        LinkFilterDto filter,
        CancellationToken cancellationToken = default);
    Task<LinkDetailDto> GetLinkByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
    Task<LinkDetailDto> CreateLinkAsync(
        LinkCreateDto createDto,
        int userId,
        CancellationToken cancellationToken = default);
    Task<LinkDetailDto> UpdateLinkAsync(
        int id,
        LinkUpdateDto updateDto,
        int userId,
        CancellationToken cancellationToken = default);
    Task<LinkDetailDto> UpdateVisibilityAsync(
        int id,
        LinkVisibilityUpdateDto updateDto,
        int userId,
        CancellationToken cancellationToken = default);
    Task DeleteLinkAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
}
