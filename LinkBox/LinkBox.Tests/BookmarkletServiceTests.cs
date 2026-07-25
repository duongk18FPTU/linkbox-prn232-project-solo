using LinkBox.BusinessObjects.DTOs.Bookmarklet;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class BookmarkletServiceTests
{
    private readonly ILinkRepository _linkRepository =
        Substitute.For<ILinkRepository>();

    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ", Platform.YouTube)]
    [InlineData("https://www.tiktok.com/@linkbox/video/741234567890", Platform.TikTok)]
    [InlineData("https://www.facebook.com/watch/?v=123456789", Platform.Facebook)]
    [InlineData("https://www.instagram.com/reel/C9LinkBox/", Platform.Instagram)]
    public async Task PrepareCaptureAsync_DetectsSupportedPlatform(
        string url,
        Platform expectedPlatform)
    {
        var service = new BookmarkletService(_linkRepository);

        var result = await service.PrepareCaptureAsync(
            new BookmarkletCaptureRequestDto { Url = url },
            42);

        Assert.Equal(expectedPlatform, result.Platform);
        Assert.Equal(expectedPlatform.ToString(), result.PlatformName);
        Assert.StartsWith("https://", result.Url);
    }

    [Fact]
    public async Task PrepareCaptureAsync_ChecksDuplicateOnlyForClaimedUser()
    {
        const string url = "https://www.youtube.com/watch?v=dQw4w9WgXcQ";
        _linkRepository.ExistsByUrlAsync(
                42,
                url,
                cancellationToken: Arg.Any<CancellationToken>())
            .Returns(true);

        var service = new BookmarkletService(_linkRepository);

        var result = await service.PrepareCaptureAsync(
            new BookmarkletCaptureRequestDto { Url = url },
            42);

        Assert.True(result.IsAlreadySaved);
        await _linkRepository.Received(1).ExistsByUrlAsync(
            42,
            url,
            cancellationToken: Arg.Any<CancellationToken>());
        await _linkRepository.DidNotReceive().ExistsByUrlAsync(
            7,
            Arg.Any<string>(),
            cancellationToken: Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("https://user:password@example.com/private")]
    [InlineData("not a url")]
    public async Task PrepareCaptureAsync_RejectsUnsafeUrl(string url)
    {
        var service = new BookmarkletService(_linkRepository);

        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            service.PrepareCaptureAsync(
                new BookmarkletCaptureRequestDto { Url = url },
                42));

        Assert.Equal(400, exception.StatusCode);
        await _linkRepository.DidNotReceiveWithAnyArgs()
            .ExistsByUrlAsync(default, default!);
    }
}
