using LinkBox.BusinessObjects.Enums;
using LinkBox.Services.Helpers;

namespace LinkBox.Tests;

public class PlatformAndThumbnailTests
{
    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ", Platform.YouTube)]
    [InlineData("https://vm.tiktok.com/ZMexample/", Platform.TikTok)]
    [InlineData("https://m.facebook.com/watch/123", Platform.Facebook)]
    [InlineData("https://www.instagram.com/p/example/", Platform.Instagram)]
    [InlineData("https://github.com/dotnet/aspnetcore", Platform.GitHub)]
    [InlineData("https://example.com/article", Platform.Other)]
    public void DetectPlatform_UsesTrustedHostname(string url, Platform expected)
    {
        Assert.Equal(expected, PlatformDetector.DetectPlatform(url));
    }

    [Theory]
    [InlineData("https://youtube.com.evil.example/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://example.com/path/youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("javascript:alert(1)")]
    [InlineData("not-a-url")]
    public void DetectPlatform_SpoofedOrInvalidUrl_ReturnsOther(string url)
    {
        Assert.Equal(Platform.Other, PlatformDetector.DetectPlatform(url));
    }

    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://youtu.be/dQw4w9WgXcQ?t=30")]
    [InlineData("https://www.youtube.com/shorts/dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com/embed/dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com/live/dQw4w9WgXcQ")]
    public void ExtractYouTubeVideoId_SupportedUrl_ReturnsId(string url)
    {
        Assert.Equal("dQw4w9WgXcQ", ThumbnailExtractor.ExtractYouTubeVideoId(url));
        Assert.Equal(
            "https://img.youtube.com/vi/dQw4w9WgXcQ/hqdefault.jpg",
            ThumbnailExtractor.GetYouTubeThumbnail(url));
    }

    [Theory]
    [InlineData("https://www.youtube.com/watch?v=short")]
    [InlineData("https://youtube.com.evil.example/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com/")]
    [InlineData("https://example.com/watch?v=dQw4w9WgXcQ")]
    public void GetYouTubeThumbnail_UnsupportedUrl_ReturnsNullFallback(string url)
    {
        Assert.Null(ThumbnailExtractor.GetYouTubeThumbnail(url));
    }

    [Theory]
    [InlineData("ftp://example.com/file")]
    [InlineData("https://user:password@example.com/private")]
    [InlineData("relative/path")]
    public void NormalizeHttpUrl_NonHttpOrUnsafeUrl_ReturnsNull(string url)
    {
        Assert.Null(UrlNormalizer.NormalizeHttpUrl(url));
    }

    [Fact]
    public void NormalizeHttpUrl_NormalizesSchemeHostAndDefaultPort()
    {
        var result = UrlNormalizer.NormalizeHttpUrl(" HTTPS://Example.COM:443/path?q=1 ");

        Assert.Equal("https://example.com/path?q=1", result);
    }
}
