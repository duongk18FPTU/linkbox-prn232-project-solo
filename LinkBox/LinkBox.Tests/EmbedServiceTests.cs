using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class EmbedServiceTests
{
    private readonly ILinkRepository _linkRepository;
    private readonly EmbedService _service;

    public EmbedServiceTests()
    {
        _linkRepository = Substitute.For<ILinkRepository>();
        _service = new EmbedService(_linkRepository);
    }

    [Fact]
    public async Task GetPreview_OwnYouTubeLink_BuildsAllowlistedPrivacyEnhancedUrl()
    {
        _linkRepository.GetAccessibleForEmbedAsync(
                17,
                4,
                Arg.Any<CancellationToken>())
            .Returns(new Link
            {
                Id = 17,
                UserId = 4,
                Url = "https://youtu.be/dQw4w9WgXcQ",
                Title = "Saved video",
                Platform = Platform.YouTube,
                Visibility = Visibility.Private
            });

        var result = await _service.GetPreviewAsync(17, userId: 4);

        Assert.True(result.IsEmbeddable);
        Assert.Equal(
            "https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ",
            result.EmbedUrl);
        Assert.Equal("https://youtu.be/dQw4w9WgXcQ", result.OriginalUrl);
        Assert.DoesNotContain("youtu.be", result.EmbedUrl);
    }

    [Fact]
    public async Task GetPreview_PublicTikTokLink_BuildsOfficialPlayerFromNumericPostId()
    {
        _linkRepository.GetAccessibleForEmbedAsync(
                22,
                8,
                Arg.Any<CancellationToken>())
            .Returns(new Link
            {
                Id = 22,
                UserId = 99,
                Url = "https://www.tiktok.com/@scout2015/video/6718335390845095173?lang=en",
                Title = "Public TikTok",
                Platform = Platform.TikTok,
                Visibility = Visibility.Public
            });

        var result = await _service.GetPreviewAsync(22, userId: 8);

        Assert.True(result.IsEmbeddable);
        Assert.Equal(
            "https://www.tiktok.com/player/v1/6718335390845095173",
            result.EmbedUrl);
        Assert.Equal(Platform.TikTok, result.Platform);
    }

    [Fact]
    public async Task GetPreview_OtherUsersPrivateLink_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.GetPreviewAsync(31, userId: 7));

        Assert.Equal("Link was not found.", exception.Message);
        await _linkRepository.Received(1).GetAccessibleForEmbedAsync(
            31,
            7,
            Arg.Any<CancellationToken>());
        await _linkRepository.DidNotReceive().GetByIdWithDetailsAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task GetPreview_UnsupportedPlatform_ReturnsSafeOriginalFallback()
    {
        _linkRepository.GetAccessibleForEmbedAsync(
                40,
                2,
                Arg.Any<CancellationToken>())
            .Returns(new Link
            {
                Id = 40,
                UserId = 2,
                Url = "https://example.com/article",
                Title = "Article",
                Platform = Platform.Other,
                Visibility = Visibility.Private
            });

        var result = await _service.GetPreviewAsync(40, userId: 2);

        Assert.False(result.IsEmbeddable);
        Assert.Null(result.EmbedUrl);
        Assert.Equal("https://example.com/article", result.OriginalUrl);
        Assert.Contains("Open the original", result.FallbackMessage);
    }

    [Fact]
    public async Task GetPreview_TikTokShortUrlWithoutPostId_ReturnsFallback()
    {
        _linkRepository.GetAccessibleForEmbedAsync(
                41,
                2,
                Arg.Any<CancellationToken>())
            .Returns(new Link
            {
                Id = 41,
                UserId = 2,
                Url = "https://vm.tiktok.com/ZMexample/",
                Title = "Short TikTok",
                Platform = Platform.TikTok,
                Visibility = Visibility.Private
            });

        var result = await _service.GetPreviewAsync(41, userId: 2);

        Assert.False(result.IsEmbeddable);
        Assert.Null(result.EmbedUrl);
        Assert.Contains("post ID", result.FallbackMessage);
    }

    [Fact]
    public async Task GetPreview_StoredPlatformIsSpoofed_ReDetectsUrlAndDoesNotEmbed()
    {
        _linkRepository.GetAccessibleForEmbedAsync(
                42,
                2,
                Arg.Any<CancellationToken>())
            .Returns(new Link
            {
                Id = 42,
                UserId = 2,
                Url = "https://youtube.com.attacker.example/watch?v=dQw4w9WgXcQ",
                Title = "Spoofed",
                Platform = Platform.YouTube,
                Visibility = Visibility.Private
            });

        var result = await _service.GetPreviewAsync(42, userId: 2);

        Assert.False(result.IsEmbeddable);
        Assert.Equal(Platform.Other, result.Platform);
        Assert.Null(result.EmbedUrl);
    }

    [Fact]
    public async Task GetPublicCatalog_MapsOnlyRepositoryPageAndPreservesPagination()
    {
        var filter = new PaginationFilter { PageIndex = 2, PageSize = 12 };
        var publicLink = new Link
        {
            Id = 55,
            UserId = 3,
            Url = "https://example.com/public",
            Title = "Public reference",
            Platform = Platform.Other,
            Visibility = Visibility.Public,
            Likes = new List<Like>
            {
                new() { Id = 1, LinkId = 55, UserId = 7 },
                new() { Id = 2, LinkId = 55, UserId = 8 }
            }
        };
        _linkRepository.GetPublicEmbedPageAsync(
                2,
                12,
                Arg.Any<CancellationToken>())
            .Returns(new PagedResponse<Link>(
                new List<Link> { publicLink },
                13,
                2,
                12));

        var result = await _service.GetPublicCatalogAsync(filter);

        var item = Assert.Single(result.Items);
        Assert.Equal(55, item.Id);
        Assert.Equal(2, item.LikeCount);
        Assert.Equal(13, result.TotalCount);
        Assert.Equal(2, result.PageIndex);
        await _linkRepository.Received(1).GetPublicEmbedPageAsync(
            2,
            12,
            Arg.Any<CancellationToken>());
    }
}
