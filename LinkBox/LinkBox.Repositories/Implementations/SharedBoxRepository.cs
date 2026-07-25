using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBox.BusinessObjects.Entities;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class SharedBoxRepository : ISharedBoxRepository
{
    private readonly SharedBoxDAO _sharedBoxDAO;

    public SharedBoxRepository(SharedBoxDAO sharedBoxDAO)
    {
        _sharedBoxDAO = sharedBoxDAO;
    }

    public async Task<PagedResponse<SharedBox>> GetAccessiblePageAsync(
        int userId,
        SharedBoxFilterDto filter,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.GetAccessiblePageAsync(userId, filter, cancellationToken);

    public async Task<SharedBox?> GetAccessibleByIdWithDetailsAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.GetAccessibleByIdWithDetailsAsync(
            id,
            userId,
            cancellationToken);

    public async Task<SharedBox?> GetOwnedByIdWithDetailsAsync(
        int id,
        int ownerId,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.GetOwnedByIdWithDetailsAsync(
            id,
            ownerId,
            cancellationToken);

    public async Task<SharedBox> CreateAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.CreateAsync(sharedBox, cancellationToken);

    public async Task UpdateAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.UpdateAsync(sharedBox, cancellationToken);

    public async Task DeleteAsync(
        SharedBox sharedBox,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.DeleteAsync(sharedBox, cancellationToken);

    public async Task<bool> AddMemberIfMissingAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.AddMemberIfMissingAsync(
            sharedBoxId,
            userId,
            cancellationToken);

    public async Task<bool> RemoveMemberAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.RemoveMemberAsync(
            sharedBoxId,
            userId,
            cancellationToken);

    public async Task<bool> AddLinkIfMissingAsync(
        int sharedBoxId,
        int linkId,
        int addedByUserId,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.AddLinkIfMissingAsync(
            sharedBoxId,
            linkId,
            addedByUserId,
            cancellationToken);

    public async Task<bool> RemoveLinkAsync(
        int sharedBoxId,
        int linkId,
        CancellationToken cancellationToken = default) =>
        await _sharedBoxDAO.RemoveLinkAsync(
            sharedBoxId,
            linkId,
            cancellationToken);
}
