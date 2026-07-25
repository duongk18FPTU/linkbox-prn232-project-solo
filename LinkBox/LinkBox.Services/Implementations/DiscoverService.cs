using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class DiscoverService : IDiscoverService
{
    private readonly ILinkRepository _linkRepository;
    private readonly ILikeRepository _likeRepository;

    public DiscoverService(
        ILinkRepository linkRepository,
        ILikeRepository likeRepository)
    {
        _linkRepository = linkRepository;
        _likeRepository = likeRepository;
    }

    public async Task<PagedResponse<DiscoverLinkDto>> GetPublicLinksAsync(
        DiscoverFilterDto filter,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var page = await _linkRepository.GetPublicPageAsync(filter, cancellationToken);
        return new PagedResponse<DiscoverLinkDto>(
            page.Items.Select(link => MapPublicLink(link, currentUserId)).ToList(),
            page.TotalCount,
            page.PageIndex,
            page.PageSize);
    }

    public async Task<DiscoverLinkDto> GetPublicLinkAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var link = await GetPublicLinkOrThrowAsync(linkId, cancellationToken);
        return MapPublicLink(link, currentUserId);
    }

    public async Task<LikeStatusDto> LikeAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        await GetPublicLinkOrThrowAsync(linkId, cancellationToken);
        await _likeRepository.AddIfMissingAsync(
            currentUserId,
            linkId,
            cancellationToken);

        return await GetLikeStatusAsync(
            linkId,
            currentUserId,
            isLiked: true,
            cancellationToken);
    }

    public async Task<LikeStatusDto> UnlikeAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        await GetPublicLinkOrThrowAsync(linkId, cancellationToken);
        await _likeRepository.RemoveIfPresentAsync(
            currentUserId,
            linkId,
            cancellationToken);

        return await GetLikeStatusAsync(
            linkId,
            currentUserId,
            isLiked: false,
            cancellationToken);
    }

    public async Task<LinkDetailDto> CloneAsync(
        int linkId,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var source = await GetPublicLinkOrThrowAsync(linkId, cancellationToken);

        if (await _linkRepository.ExistsByUrlAsync(
            currentUserId,
            source.Url,
            cancellationToken: cancellationToken))
        {
            throw new BadRequestException("This URL is already saved in My Links.");
        }

        var clone = new Link
        {
            Url = source.Url,
            Title = source.Title,
            Note = source.Note,
            Platform = source.Platform,
            ThumbnailUrl = source.ThumbnailUrl,
            Visibility = Visibility.Private,
            UserId = currentUserId,
            CategoryId = null,
            CreatedAt = DateTime.UtcNow,
            LinkTags = source.LinkTags
                .Select(linkTag => new LinkTag { TagId = linkTag.TagId })
                .ToList()
        };

        var created = await _linkRepository.CreateAsync(clone);
        return new LinkDetailDto
        {
            Id = created.Id,
            Url = created.Url,
            Title = created.Title,
            Note = created.Note,
            Platform = created.Platform,
            PlatformName = created.Platform.ToString(),
            ThumbnailUrl = created.ThumbnailUrl,
            Visibility = created.Visibility,
            CategoryId = null,
            CategoryName = null,
            Tags = source.LinkTags
                .Select(linkTag => linkTag.Tag.Name)
                .OrderBy(name => name)
                .ToList(),
            LikeCount = 0,
            CreatedAt = created.CreatedAt,
            UpdatedAt = null
        };
    }

    private async Task<Link> GetPublicLinkOrThrowAsync(
        int linkId,
        CancellationToken cancellationToken)
    {
        return await _linkRepository.GetPublicByIdWithDetailsAsync(
            linkId,
            cancellationToken)
            ?? throw new NotFoundException("Public link was not found.");
    }

    private async Task<LikeStatusDto> GetLikeStatusAsync(
        int linkId,
        int currentUserId,
        bool isLiked,
        CancellationToken cancellationToken)
    {
        return new LikeStatusDto
        {
            LinkId = linkId,
            LikeCount = await _likeRepository.CountByLinkIdAsync(
                linkId,
                cancellationToken),
            IsLikedByCurrentUser = isLiked
        };
    }

    private static DiscoverLinkDto MapPublicLink(Link link, int currentUserId) => new()
    {
        Id = link.Id,
        Url = link.Url,
        Title = link.Title,
        Note = link.Note,
        Platform = link.Platform,
        PlatformName = link.Platform.ToString(),
        ThumbnailUrl = link.ThumbnailUrl,
        OwnerUsername = link.User.Username,
        Tags = link.LinkTags
            .Select(linkTag => linkTag.Tag.Name)
            .OrderBy(name => name)
            .ToList(),
        LikeCount = link.Likes.Count,
        IsLikedByCurrentUser = link.Likes.Any(like => like.UserId == currentUserId),
        CreatedAt = link.CreatedAt
    };
}
