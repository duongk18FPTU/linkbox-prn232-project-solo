using LinkBoxRazorPagesClient.Services;

namespace LinkBox.Tests;

public class BookmarkletScriptBuilderTests
{
    [Fact]
    public void Build_CapturesAndEncodesCurrentBrowserUrl()
    {
        var script = BookmarkletScriptBuilder.Build(
            "https://linkbox.example/MyLinks/Create");

        Assert.StartsWith("javascript:", script);
        Assert.Contains("window.location.href", script);
        Assert.Contains("encodeURIComponent", script);
        Assert.Contains(
            "https://linkbox.example/MyLinks/Create?url=",
            script);
    }

    [Fact]
    public void Build_DoesNotEmbedJwtTokenOrSecret()
    {
        var script = BookmarkletScriptBuilder.Build(
            "https://linkbox.example/MyLinks/Create");

        Assert.DoesNotContain("jwt", script, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("token", script, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", script, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Authorization", script, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("https://user:password@linkbox.example/MyLinks/Create")]
    [InlineData("/MyLinks/Create")]
    public void Build_RejectsUnsafeAddLinkTarget(string target)
    {
        Assert.Throws<ArgumentException>(() =>
            BookmarkletScriptBuilder.Build(target));
    }
}
