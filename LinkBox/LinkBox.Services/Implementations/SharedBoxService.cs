using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBox.BusinessObjects.Entities;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class SharedBoxService : ISharedBoxService
{
    private readonly ISharedBoxRepository _sharedBoxRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILinkRepository _linkRepository;

    public SharedBoxService(
        ISharedBoxRepository sharedBoxRepository,
        IUserRepository userRepository,
        ILinkRepository linkRepository)
    {
        _sharedBoxRepository = sharedBoxRepository;
        _userRepository = userRepository;
        _linkRepository = linkRepository;
    }

    public async Task<PagedResponse<SharedBoxSummaryDto>> GetUserSharedBoxesAsync(
        int userId,
        SharedBoxFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        filter.Scope = NormalizeScope(filter.Scope);
        var page = await _sharedBoxRepository.GetAccessiblePageAsync(
            userId,
            filter,
            cancellationToken);

        return new PagedResponse<SharedBoxSummaryDto>(
            page.Items.Select(box => MapToSummary(box, userId)).ToList(),
            page.TotalCount,
            page.PageIndex,
            page.PageSize);
    }

    public async Task<SharedBoxDetailDto> GetSharedBoxByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetAccessibleBoxOrThrowAsync(
            id,
            userId,
            cancellationToken);
        return MapToDetail(box, userId);
    }

    public async Task<SharedBoxDetailDto> CreateSharedBoxAsync(
        SharedBoxCreateDto dto,
        int ownerId,
        CancellationToken cancellationToken = default)
    {
        var box = new SharedBox
        {
            Name = NormalizeName(dto.Name),
            Description = NormalizeDescription(dto.Description),
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _sharedBoxRepository.CreateAsync(box, cancellationToken);
        var details = await _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
            created.Id,
            ownerId,
            cancellationToken);

        return MapToDetail(details ?? created, ownerId);
    }

    public async Task<SharedBoxDetailDto> UpdateSharedBoxAsync(
        int id,
        SharedBoxUpdateDto dto,
        int ownerId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetOwnedBoxOrThrowAsync(id, ownerId, cancellationToken);
        box.Name = NormalizeName(dto.Name);
        box.Description = NormalizeDescription(dto.Description);
        box.UpdatedAt = DateTime.UtcNow;

        await _sharedBoxRepository.UpdateAsync(box, cancellationToken);
        return MapToDetail(box, ownerId);
    }

    public async Task DeleteSharedBoxAsync(
        int id,
        int ownerId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetOwnedBoxOrThrowAsync(id, ownerId, cancellationToken);
        await _sharedBoxRepository.DeleteAsync(box, cancellationToken);
    }

    public async Task<SharedBoxMemberDto> InviteMemberAsync(
        int sharedBoxId,
        SharedBoxInviteDto dto,
        int ownerId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetOwnedBoxOrThrowAsync(
            sharedBoxId,
            ownerId,
            cancellationToken);
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var memberUser = await _userRepository.GetByEmailAsync(normalizedEmail)
            ?? throw new NotFoundException(
                "A registered account with that email was not found.");

        if (memberUser.Id == ownerId)
        {
            throw new BadRequestException(
                "You cannot invite yourself to your own shared box.");
        }

        if (box.Members.Any(member => member.UserId == memberUser.Id))
        {
            throw new BadRequestException("This user is already a member.");
        }

        var added = await _sharedBoxRepository.AddMemberIfMissingAsync(
            sharedBoxId,
            memberUser.Id,
            cancellationToken);
        if (!added)
        {
            throw new BadRequestException("This user is already a member.");
        }

        var refreshed = await GetOwnedBoxOrThrowAsync(
            sharedBoxId,
            ownerId,
            cancellationToken);
        var member = refreshed.Members.First(item => item.UserId == memberUser.Id);
        return MapToMember(member);
    }

    public async Task RemoveMemberAsync(
        int sharedBoxId,
        int memberUserId,
        int ownerId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetOwnedBoxOrThrowAsync(
            sharedBoxId,
            ownerId,
            cancellationToken);
        if (!box.Members.Any(member => member.UserId == memberUserId))
        {
            throw new NotFoundException("Shared box member was not found.");
        }

        var removed = await _sharedBoxRepository.RemoveMemberAsync(
            sharedBoxId,
            memberUserId,
            cancellationToken);
        if (!removed)
        {
            throw new NotFoundException("Shared box member was not found.");
        }
    }

    public async Task LeaveSharedBoxAsync(
        int sharedBoxId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetAccessibleBoxOrThrowAsync(
            sharedBoxId,
            userId,
            cancellationToken);
        if (box.OwnerId == userId)
        {
            throw new BadRequestException(
                "The owner cannot leave the shared box. Delete it or transfer ownership first.");
        }

        var removed = await _sharedBoxRepository.RemoveMemberAsync(
            sharedBoxId,
            userId,
            cancellationToken);
        if (!removed)
        {
            throw new NotFoundException("Shared box membership was not found.");
        }
    }

    public async Task<SharedBoxLinkDto> AddLinkAsync(
        int sharedBoxId,
        SharedBoxAddLinkDto dto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetAccessibleBoxOrThrowAsync(
            sharedBoxId,
            userId,
            cancellationToken);
        if (box.SharedBoxLinks.Any(item => item.LinkId == dto.LinkId))
        {
            throw new BadRequestException("This link is already in the shared box.");
        }

        _ = await _linkRepository.GetOwnedByIdWithDetailsAsync(
                dto.LinkId,
                userId,
                cancellationToken)
            ?? throw new NotFoundException("Link was not found in your library.");

        var added = await _sharedBoxRepository.AddLinkIfMissingAsync(
            sharedBoxId,
            dto.LinkId,
            userId,
            cancellationToken);
        if (!added)
        {
            throw new BadRequestException("This link is already in the shared box.");
        }

        var refreshed = await GetAccessibleBoxOrThrowAsync(
            sharedBoxId,
            userId,
            cancellationToken);
        var sharedLink = refreshed.SharedBoxLinks.First(
            item => item.LinkId == dto.LinkId);

        return MapToLink(sharedLink, refreshed.OwnerId == userId, userId);
    }

    public async Task RemoveLinkAsync(
        int sharedBoxId,
        int linkId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var box = await GetAccessibleBoxOrThrowAsync(
            sharedBoxId,
            userId,
            cancellationToken);
        var sharedLink = box.SharedBoxLinks.FirstOrDefault(
            item => item.LinkId == linkId)
            ?? throw new NotFoundException("Shared box link was not found.");

        if (box.OwnerId != userId && sharedLink.AddedByUserId != userId)
        {
            throw new ForbiddenException(
                "Members can only remove links they contributed.");
        }

        var removed = await _sharedBoxRepository.RemoveLinkAsync(
            sharedBoxId,
            linkId,
            cancellationToken);
        if (!removed)
        {
            throw new NotFoundException("Shared box link was not found.");
        }
    }

    private async Task<SharedBox> GetAccessibleBoxOrThrowAsync(
        int id,
        int userId,
        CancellationToken cancellationToken)
    {
        return await _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                id,
                userId,
                cancellationToken)
            ?? throw new NotFoundException("Shared box was not found.");
    }

    private async Task<SharedBox> GetOwnedBoxOrThrowAsync(
        int id,
        int ownerId,
        CancellationToken cancellationToken)
    {
        return await _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                id,
                ownerId,
                cancellationToken)
            ?? throw new NotFoundException("Shared box was not found.");
    }

    private static string NormalizeScope(string? scope)
    {
        var normalized = scope?.Trim().ToLowerInvariant() ?? "all";
        if (normalized is not ("all" or "owned" or "joined"))
        {
            throw new BadRequestException("Scope must be all, owned, or joined.");
        }

        return normalized;
    }

    private static string NormalizeName(string name)
    {
        var normalized = name.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new BadRequestException("Shared box name is required.");
        }

        if (normalized.Length > 200)
        {
            throw new BadRequestException(
                "Shared box name must not exceed 200 characters.");
        }

        return normalized;
    }

    private static string? NormalizeDescription(string? description)
    {
        var normalized = description?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return null;
        }

        if (normalized.Length > 500)
        {
            throw new BadRequestException(
                "Description must not exceed 500 characters.");
        }

        return normalized;
    }

    private static SharedBoxSummaryDto MapToSummary(SharedBox box, int userId) => new()
    {
        Id = box.Id,
        Name = box.Name,
        Description = box.Description,
        OwnerId = box.OwnerId,
        OwnerUsername = box.Owner.Username,
        IsOwner = box.OwnerId == userId,
        CollaboratorCount = box.Members.Count + 1,
        LinkCount = box.SharedBoxLinks.Count,
        CreatedAt = box.CreatedAt,
        UpdatedAt = box.UpdatedAt
    };

    private static SharedBoxDetailDto MapToDetail(SharedBox box, int userId)
    {
        var isOwner = box.OwnerId == userId;
        return new SharedBoxDetailDto
        {
            Id = box.Id,
            Name = box.Name,
            Description = box.Description,
            OwnerId = box.OwnerId,
            OwnerUsername = box.Owner?.Username ?? string.Empty,
            OwnerEmail = box.Owner?.Email ?? string.Empty,
            IsOwner = isOwner,
            CreatedAt = box.CreatedAt,
            UpdatedAt = box.UpdatedAt,
            Members = box.Members
                .OrderBy(member => member.User.Username)
                .Select(MapToMember)
                .ToList(),
            Links = box.SharedBoxLinks
                .OrderByDescending(item => item.AddedAt)
                .Select(item => MapToLink(item, isOwner, userId))
                .ToList()
        };
    }

    private static SharedBoxMemberDto MapToMember(SharedBoxMember member) => new()
    {
        UserId = member.UserId,
        Username = member.User.Username,
        Email = member.User.Email,
        JoinedAt = member.JoinedAt
    };

    private static SharedBoxLinkDto MapToLink(
        SharedBoxLink item,
        bool isOwner,
        int userId) => new()
        {
            LinkId = item.LinkId,
            Url = item.Link.Url,
            Title = item.Link.Title,
            Note = item.Link.Note,
            Platform = item.Link.Platform,
            PlatformName = item.Link.Platform.ToString(),
            ThumbnailUrl = item.Link.ThumbnailUrl,
            AddedByUserId = item.AddedByUserId,
            AddedByUsername = item.AddedByUser.Username,
            AddedAt = item.AddedAt,
            CanRemove = isOwner || item.AddedByUserId == userId
        };
}
