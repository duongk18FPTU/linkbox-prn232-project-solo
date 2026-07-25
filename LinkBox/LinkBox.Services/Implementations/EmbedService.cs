using System.Text.RegularExpressions;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Embed;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Helpers;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class EmbedService : IEmbedService
{
    private static readonly Regex TikTokPostIdPattern = new(
        "^[0-9]{5,30}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly HashSet<string> AllowedEmbedHosts = new(
        StringComparer.OrdinalIgnoreCase)
    {
        "www.youtube-nocookie.com",
        "www.tiktok.com"
    };

    private readonly ILinkRepository _linkRepository;

    public EmbedService(ILinkRepository linkRepository)
    {
        _linkRepository = linkRepository;
    }

    public async Task<LinkEmbedPreviewDto> GetPreviewAsync(
        int linkId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var link = await _linkRepository.GetAccessibleForEmbedAsync(
            linkId,
            userId,
            cancellationToken)
            ?? throw new NotFoundException("Link was not found.");

        var originalUrl = UrlNormalizer.NormalizeHttpUrl(link.Url)
            ?? throw new NotFoundException("Link was not found.");
        var platform = PlatformDetector.DetectPlatform(originalUrl);
        var embedUrl = BuildEmbedUrl(originalUrl, platform);

        return new LinkEmbedPreviewDto
        {
            LinkId = link.Id,
            Title = link.Title,
            Platform = platform,
            PlatformName = platform.ToString(),
            IsEmbeddable = embedUrl is not null,
            EmbedUrl = embedUrl,
            OriginalUrl = originalUrl,
            FallbackMessage = GetFallbackMessage(platform, embedUrl is not null)
        };
    }

    public async Task<PagedResponse<EmbedCatalogItemDto>> GetPublicCatalogAsync(
        PaginationFilter filter,
        CancellationToken cancellationToken = default)
    {
        var page = await _linkRepository.GetPublicEmbedPageAsync(
            filter.PageIndex,
            filter.PageSize,
            cancellationToken);

        return new PagedResponse<EmbedCatalogItemDto>(
            page.Items.Select(MapCatalogItem).ToList(),
            page.TotalCount,
            page.PageIndex,
            page.PageSize);
    }

    private static string? BuildEmbedUrl(string originalUrl, Platform platform)
    {
        string? candidate = platform switch
        {
            Platform.YouTube => BuildYouTubeEmbedUrl(originalUrl),
            Platform.TikTok => BuildTikTokEmbedUrl(originalUrl),
            _ => null
        };

        return IsAllowedEmbedUrl(candidate) ? candidate : null;
    }

    private static string? BuildYouTubeEmbedUrl(string originalUrl)
    {
        var videoId = ThumbnailExtractor.ExtractYouTubeVideoId(originalUrl);
        return videoId is null
            ? null
            : $"https://www.youtube-nocookie.com/embed/{videoId}";
    }

    private static string? BuildTikTokEmbedUrl(string originalUrl)
    {
        if (!UrlNormalizer.TryParseHttpUrl(originalUrl, out var uri)
            || PlatformDetector.DetectPlatform(originalUrl) != Platform.TikTok)
        {
            return null;
        }

        var segments = uri.AbsolutePath
            .Split('/', StringSplitOptions.RemoveEmptyEntries);

        for (var index = 0; index < segments.Length - 1; index++)
        {
            if (segments[index].Equals("video", StringComparison.OrdinalIgnoreCase)
                && TikTokPostIdPattern.IsMatch(segments[index + 1]))
            {
                return $"https://www.tiktok.com/player/v1/{segments[index + 1]}";
            }
        }

        return null;
    }

    private static bool IsAllowedEmbedUrl(string? value)
    {
        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && uri.Scheme == Uri.UriSchemeHttps
            && AllowedEmbedHosts.Contains(uri.IdnHost)
            && string.IsNullOrEmpty(uri.UserInfo);
    }

    private static string GetFallbackMessage(Platform platform, bool isEmbeddable)
    {
        if (isEmbeddable)
        {
            return "If the player reports that this content is unavailable, open the original link.";
        }

        return platform switch
        {
            Platform.YouTube => "This YouTube URL does not contain a supported video ID. Open the original link instead.",
            Platform.TikTok => "This TikTok URL does not expose a supported post ID. Open the original link instead.",
            _ => "Inline preview is not available for this platform. Open the original link instead."
        };
    }

    private static EmbedCatalogItemDto MapCatalogItem(Link link) => new()
    {
        Id = link.Id,
        Title = link.Title,
        Platform = link.Platform,
        PlatformName = link.Platform.ToString(),
        ThumbnailUrl = link.ThumbnailUrl,
        LikeCount = link.Likes.Count,
        CreatedAt = link.CreatedAt
    };
}
