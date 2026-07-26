using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Helpers;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class LinkService : ILinkService
{
    private const int MaxTagCount = 20;

    private readonly ILinkRepository _linkRepository;
    private readonly ITagRepository _tagRepository;
    private readonly ICategoryRepository _categoryRepository;

    public LinkService(
        ILinkRepository linkRepository,
        ITagRepository tagRepository,
        ICategoryRepository categoryRepository)
    {
        _linkRepository = linkRepository;
        _tagRepository = tagRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResponse<LinkListItemDto>> GetUserLinksAsync(
        int userId,
        LinkFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var page = await _linkRepository.GetOwnedPageAsync(userId, filter, cancellationToken);
        return new PagedResponse<LinkListItemDto>(
            page.Items.Select(MapToListItem).ToList(),
            page.TotalCount,
            page.PageIndex,
            page.PageSize);
    }

    public async Task<LinkDetailDto> GetLinkByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var link = await GetOwnedLinkOrThrowAsync(id, userId, cancellationToken);
        return MapToDetail(link);
    }

    public async Task<LinkDetailDto> CreateLinkAsync(
        LinkCreateDto createDto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var normalizedUrl = NormalizeUrlOrThrow(createDto.Url);
        var title = NormalizeTitle(createDto.Title);
        var tags = NormalizeTags(createDto.Tags);

        ValidateVisibility(createDto.Visibility);
        await ValidateCategoryOwnershipAsync(
            createDto.CategoryId,
            userId,
            cancellationToken);

        if (await _linkRepository.ExistsByUrlAsync(
            userId,
            normalizedUrl,
            cancellationToken: cancellationToken))
        {
            throw new BadRequestException("This URL is already saved in My Links.");
        }

        var platform = PlatformDetector.DetectPlatform(normalizedUrl);
        var link = new Link
        {
            Url = normalizedUrl,
            Title = title,
            Note = NormalizeNote(createDto.Note),
            Platform = platform,
            ThumbnailUrl = platform == Platform.YouTube
                ? ThumbnailExtractor.GetYouTubeThumbnail(normalizedUrl)
                : null,
            Visibility = createDto.Visibility,
            UserId = userId,
            CategoryId = createDto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var tagName in tags)
        {
            var tag = await _tagRepository.GetOrCreateAsync(tagName);
            link.LinkTags.Add(new LinkTag { Tag = tag });
        }

        var created = await _linkRepository.CreateAsync(link);
        var details = await _linkRepository.GetOwnedByIdWithDetailsAsync(
            created.Id,
            userId,
            cancellationToken);

        return MapToDetail(details ?? created);
    }

    public async Task<LinkDetailDto> UpdateLinkAsync(
        int id,
        LinkUpdateDto updateDto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var link = await GetOwnedLinkOrThrowAsync(id, userId, cancellationToken);
        var normalizedUrl = NormalizeUrlOrThrow(updateDto.Url);
        var tags = NormalizeTags(updateDto.Tags);

        ValidateVisibility(updateDto.Visibility);
        await ValidateCategoryOwnershipAsync(
            updateDto.CategoryId,
            userId,
            cancellationToken);

        if (await _linkRepository.ExistsByUrlAsync(
            userId,
            normalizedUrl,
            excludeId: id,
            cancellationToken))
        {
            throw new BadRequestException("This URL is already saved in My Links.");
        }

        link.Url = normalizedUrl;
        link.Title = NormalizeTitle(updateDto.Title);
        link.Note = NormalizeNote(updateDto.Note);
        link.Platform = PlatformDetector.DetectPlatform(normalizedUrl);
        link.ThumbnailUrl = link.Platform == Platform.YouTube
            ? ThumbnailExtractor.GetYouTubeThumbnail(normalizedUrl)
            : null;
        link.Visibility = updateDto.Visibility;
        link.CategoryId = updateDto.CategoryId;
        link.UpdatedAt = DateTime.UtcNow;

        var resolvedTags = new List<Tag>();
        foreach (var tagName in tags)
        {
            var tag = await _tagRepository.GetOrCreateAsync(tagName);
            resolvedTags.Add(tag);
        }

        var desiredTagIds = resolvedTags.Select(tag => tag.Id).ToHashSet();
        foreach (var existing in link.LinkTags.Where(lt => !desiredTagIds.Contains(lt.TagId)).ToList())
        {
            link.LinkTags.Remove(existing);
        }

        var existingTagIds = link.LinkTags.Select(lt => lt.TagId).ToHashSet();
        foreach (var tag in resolvedTags.Where(tag => !existingTagIds.Contains(tag.Id)))
        {
            link.LinkTags.Add(new LinkTag { LinkId = link.Id, Tag = tag, TagId = tag.Id });
        }

        await _linkRepository.UpdateAsync(link);

        var details = await _linkRepository.GetOwnedByIdWithDetailsAsync(
            id,
            userId,
            cancellationToken);

        return MapToDetail(details ?? link);
    }

    public async Task DeleteLinkAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var link = await GetOwnedLinkOrThrowAsync(id, userId, cancellationToken);
        await _linkRepository.DeleteAsync(link);
    }

    public async Task<LinkDetailDto> UpdateVisibilityAsync(
        int id,
        LinkVisibilityUpdateDto updateDto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var link = await GetOwnedLinkOrThrowAsync(id, userId, cancellationToken);
        ValidateVisibility(updateDto.Visibility);

        if (link.Visibility != updateDto.Visibility)
        {
            link.Visibility = updateDto.Visibility;
            link.UpdatedAt = DateTime.UtcNow;
            await _linkRepository.UpdateAsync(link);
        }

        return MapToDetail(link);
    }

    private async Task<Link> GetOwnedLinkOrThrowAsync(
        int id,
        int userId,
        CancellationToken cancellationToken)
    {
        return await _linkRepository.GetOwnedByIdWithDetailsAsync(id, userId, cancellationToken)
            ?? throw new NotFoundException($"Link with id {id} was not found.");
    }

    private async Task ValidateCategoryOwnershipAsync(
        int? categoryId,
        int userId,
        CancellationToken cancellationToken)
    {
        if (!categoryId.HasValue)
        {
            return;
        }

        var category = await _categoryRepository.GetOwnedByIdAsync(
            categoryId.Value,
            userId,
            cancellationToken);
        if (category is null)
        {
            throw new NotFoundException("Category was not found.");
        }
    }

    private static string NormalizeUrlOrThrow(string url)
    {
        var normalized = UrlNormalizer.NormalizeHttpUrl(url)
            ?? throw new BadRequestException("URL must be an absolute http or https address.");

        if (normalized.Length > 2048)
        {
            throw new BadRequestException("URL must not exceed 2048 characters.");
        }

        return normalized;
    }

    private static string NormalizeTitle(string title)
    {
        var normalized = title.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new BadRequestException("Title is required.");
        }

        if (normalized.Length > 500)
        {
            throw new BadRequestException("Title must not exceed 500 characters.");
        }

        return normalized;
    }

    private static string? NormalizeNote(string? note)
    {
        var normalized = note?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return null;
        }

        if (normalized.Length > 1000)
        {
            throw new BadRequestException("Note must not exceed 1000 characters.");
        }

        return normalized;
    }

    private static IReadOnlyList<string> NormalizeTags(IEnumerable<string>? tagNames)
    {
        var tags = (tagNames ?? Enumerable.Empty<string>())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim().ToLowerInvariant())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (tags.Count > MaxTagCount)
        {
            throw new BadRequestException($"A link can have at most {MaxTagCount} tags.");
        }

        if (tags.Any(name => name.Length > 100))
        {
            throw new BadRequestException("Each tag must not exceed 100 characters.");
        }

        return tags;
    }

    private static void ValidateVisibility(Visibility visibility)
    {
        if (!Enum.IsDefined(visibility))
        {
            throw new BadRequestException("Visibility is invalid.");
        }
    }

    private static LinkListItemDto MapToListItem(Link link) => new()
    {
        Id = link.Id,
        Url = link.Url,
        Title = link.Title,
        Note = link.Note,
        Platform = link.Platform,
        PlatformName = link.Platform.ToString(),
        ThumbnailUrl = link.ThumbnailUrl,
        Visibility = link.Visibility,
        CategoryId = link.CategoryId,
        CategoryName = link.Category?.Name,
        Tags = link.LinkTags.Select(lt => lt.Tag.Name).OrderBy(name => name).ToList(),
        LikeCount = link.Likes.Count,
        CreatedAt = link.CreatedAt,
        UpdatedAt = link.UpdatedAt
    };

    private static LinkDetailDto MapToDetail(Link link) => new()
    {
        Id = link.Id,
        Url = link.Url,
        Title = link.Title,
        Note = link.Note,
        Platform = link.Platform,
        PlatformName = link.Platform.ToString(),
        ThumbnailUrl = link.ThumbnailUrl,
        Visibility = link.Visibility,
        CategoryId = link.CategoryId,
        CategoryName = link.Category?.Name,
        Tags = link.LinkTags.Select(lt => lt.Tag.Name).OrderBy(name => name).ToList(),
        LikeCount = link.Likes.Count,
        CreatedAt = link.CreatedAt,
        UpdatedAt = link.UpdatedAt
    };
}
