using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;

namespace LinkBox.Services.Interfaces;

public interface ISharedBoxService
{
    Task<PagedResponse<SharedBoxSummaryDto>> GetUserSharedBoxesAsync(
        int userId,
        SharedBoxFilterDto filter,
        CancellationToken cancellationToken = default);
    Task<SharedBoxDetailDto> GetSharedBoxByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
    Task<SharedBoxDetailDto> CreateSharedBoxAsync(
        SharedBoxCreateDto dto,
        int ownerId,
        CancellationToken cancellationToken = default);
    Task<SharedBoxDetailDto> UpdateSharedBoxAsync(
        int id,
        SharedBoxUpdateDto dto,
        int ownerId,
        CancellationToken cancellationToken = default);
    Task DeleteSharedBoxAsync(
        int id,
        int ownerId,
        CancellationToken cancellationToken = default);
    Task<SharedBoxMemberDto> InviteMemberAsync(
        int sharedBoxId,
        SharedBoxInviteDto dto,
        int ownerId,
        CancellationToken cancellationToken = default);
    Task RemoveMemberAsync(
        int sharedBoxId,
        int memberUserId,
        int ownerId,
        CancellationToken cancellationToken = default);
    Task LeaveSharedBoxAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default);
    Task<SharedBoxLinkDto> AddLinkAsync(
        int sharedBoxId,
        SharedBoxAddLinkDto dto,
        int userId,
        CancellationToken cancellationToken = default);
    Task RemoveLinkAsync(
        int sharedBoxId,
        int linkId,
        int userId,
        CancellationToken cancellationToken = default);
}
