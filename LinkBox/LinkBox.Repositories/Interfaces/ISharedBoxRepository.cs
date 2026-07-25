using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.Repositories.Interfaces;

public interface ISharedBoxRepository
{
    Task<PagedResponse<SharedBox>> GetAccessiblePageAsync(
        int userId,
        SharedBoxFilterDto filter,
        CancellationToken cancellationToken = default);
    Task<SharedBox?> GetAccessibleByIdWithDetailsAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);
    Task<SharedBox?> GetOwnedByIdWithDetailsAsync(
        int id,
        int ownerId,
        CancellationToken cancellationToken = default);
    Task<SharedBox> CreateAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default);
    Task UpdateAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default);
    Task DeleteAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default);
    Task<bool> AddMemberIfMissingAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default);
    Task<bool> RemoveMemberAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default);
    Task<bool> AddLinkIfMissingAsync(
        int sharedBoxId,
        int linkId,
        int addedByUserId,
        CancellationToken cancellationToken = default);
    Task<bool> RemoveLinkAsync(
        int sharedBoxId,
        int linkId,
        CancellationToken cancellationToken = default);
}
