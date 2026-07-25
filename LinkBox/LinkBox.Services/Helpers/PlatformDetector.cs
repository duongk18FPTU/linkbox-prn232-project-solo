using LinkBox.BusinessObjects.Enums;

namespace LinkBox.Services.Helpers;

public static class PlatformDetector
{
    public static Platform DetectPlatform(string url)
    {
        if (!UrlNormalizer.TryParseHttpUrl(url, out var uri))
        {
            return Platform.Other;
        }

        var host = uri.IdnHost;

        if (IsHostOrSubdomain(host, "youtube.com") || IsHostOrSubdomain(host, "youtu.be"))
        {
            return Platform.YouTube;
        }

        if (IsHostOrSubdomain(host, "tiktok.com"))
        {
            return Platform.TikTok;
        }

        if (IsHostOrSubdomain(host, "facebook.com")
            || IsHostOrSubdomain(host, "fb.watch")
            || IsHostOrSubdomain(host, "fb.com"))
        {
            return Platform.Facebook;
        }

        if (IsHostOrSubdomain(host, "instagram.com"))
        {
            return Platform.Instagram;
        }

        if (IsHostOrSubdomain(host, "github.com"))
        {
            return Platform.GitHub;
        }

        return Platform.Other;
    }

    private static bool IsHostOrSubdomain(string host, string domain) =>
        host.Equals(domain, StringComparison.OrdinalIgnoreCase)
        || host.EndsWith($".{domain}", StringComparison.OrdinalIgnoreCase);
}
