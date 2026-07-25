using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Interfaces;
using LinkBox.Services.Helpers;

namespace LinkBox.Services.Implementations;

public class LinkService : ILinkService
{
    private readonly ILinkRepository _linkRepository;
    private readonly ILikeRepository _likeRepository;
    private readonly ITagRepository _tagRepository;
    private readonly ICategoryRepository _categoryRepository;

    public LinkService(
        ILinkRepository linkRepository,
        ILikeRepository likeRepository,
        ITagRepository tagRepository,
        ICategoryRepository categoryRepository)
    {
        _linkRepository = linkRepository;
        _likeRepository = likeRepository;
        _tagRepository = tagRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<LinkResponseDto>> GetUserLinksAsync(int userId)
    {
        var links = await _linkRepository.GetByUserIdAsync(userId);
        return links.Select(l => MapToResponseDto(l, userId)).ToList();
    }

    public async Task<List<LinkResponseDto>> GetPublicLinksAsync(int currentUserId)
    {
        var links = await _linkRepository.GetPublicLinksAsync();
        return links.Select(l => MapToResponseDto(l, currentUserId)).ToList();
    }

    public async Task<LinkResponseDto?> GetLinkByIdAsync(int id, int currentUserId)
    {
        var link = await _linkRepository.GetByIdWithDetailsAsync(id);
        if (link == null) return null;
        return MapToResponseDto(link, currentUserId);
    }

    public async Task<LinkResponseDto> CreateLinkAsync(LinkCreateDto createDto, int userId)
    {
        var platform = PlatformDetector.DetectPlatform(createDto.Url);
        var thumbnailUrl = platform == Platform.YouTube ? ThumbnailExtractor.GetYouTubeThumbnail(createDto.Url) : null;

        var link = new Link
        {
            Url = createDto.Url,
            Title = createDto.Title,
            Note = createDto.Note,
            Platform = platform,
            ThumbnailUrl = thumbnailUrl,
            Visibility = createDto.Visibility,
            UserId = userId,
            CategoryId = createDto.CategoryId
        };

        if (createDto.Tags != null && createDto.Tags.Any())
        {
            foreach (var tagName in createDto.Tags)
            {
                var tag = await _tagRepository.GetOrCreateAsync(tagName);
                link.LinkTags.Add(new LinkTag { Tag = tag });
            }
        }

        var createdLink = await _linkRepository.CreateAsync(link);
        // Refresh details for mapping
        var details = await _linkRepository.GetByIdWithDetailsAsync(createdLink.Id);
        return MapToResponseDto(details ?? createdLink, userId);
    }

    public async Task<bool> UpdateLinkAsync(int id, LinkUpdateDto updateDto, int userId)
    {
        var link = await _linkRepository.GetByIdWithDetailsAsync(id);
        if (link == null || link.UserId != userId) return false;

        if (updateDto.Title != null) link.Title = updateDto.Title;
        if (updateDto.Note != null) link.Note = updateDto.Note;
        if (updateDto.Visibility.HasValue) link.Visibility = updateDto.Visibility.Value;
        if (updateDto.CategoryId.HasValue) link.CategoryId = updateDto.CategoryId == 0 ? null : updateDto.CategoryId;

        if (updateDto.Tags != null)
        {
            link.LinkTags.Clear();
            foreach (var tagName in updateDto.Tags)
            {
                var tag = await _tagRepository.GetOrCreateAsync(tagName);
                link.LinkTags.Add(new LinkTag { Tag = tag });
            }
        }

        await _linkRepository.UpdateAsync(link);
        return true;
    }

    public async Task<bool> DeleteLinkAsync(int id, int userId)
    {
        var link = await _linkRepository.GetByIdAsync(id);
        if (link == null || link.UserId != userId) return false;

        await _linkRepository.DeleteAsync(link);
        return true;
    }

    public async Task<List<LinkResponseDto>> SearchLinksAsync(int userId, string? keyword, int? categoryId, Platform? platform)
    {
        var links = await _linkRepository.SearchAsync(userId, keyword, categoryId, platform);
        return links.Select(l => MapToResponseDto(l, userId)).ToList();
    }

    public async Task<bool> ToggleLikeAsync(int linkId, int userId)
    {
        var existingLike = await _likeRepository.GetByUserAndLinkAsync(userId, linkId);
        if (existingLike != null)
        {
            await _likeRepository.DeleteAsync(existingLike);
            return false; // Unliked
        }

        var like = new Like
        {
            UserId = userId,
            LinkId = linkId
        };
        await _likeRepository.CreateAsync(like);
        return true; // Liked
    }

    private LinkResponseDto MapToResponseDto(Link link, int currentUserId)
    {
        return new LinkResponseDto
        {
            Id = link.Id,
            Url = link.Url,
            Title = link.Title,
            Note = link.Note,
            Platform = link.Platform,
            PlatformName = link.Platform.ToString(),
            ThumbnailUrl = link.ThumbnailUrl,
            Visibility = link.Visibility,
            UserId = link.UserId,
            Username = link.User?.Username ?? string.Empty,
            CategoryId = link.CategoryId,
            CategoryName = link.Category?.Name,
            Tags = link.LinkTags.Select(lt => lt.Tag.Name).ToList(),
            LikeCount = link.Likes?.Count ?? 0,
            IsLikedByCurrentUser = link.Likes?.Any(l => l.UserId == currentUserId) ?? false,
            CreatedAt = link.CreatedAt
        };
    }
}
