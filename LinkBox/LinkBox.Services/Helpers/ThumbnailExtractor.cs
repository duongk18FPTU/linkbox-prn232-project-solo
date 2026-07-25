using System.Text.RegularExpressions;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.Services.Helpers;

public static class ThumbnailExtractor
{
    private static readonly Regex YouTubeIdPattern = new(
        "^[A-Za-z0-9_-]{11}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string? GetYouTubeThumbnail(string url)
    {
        var videoId = ExtractYouTubeVideoId(url);
        if (videoId is null)
        {
            return null;
        }

        return $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg";
    }

    public static string? ExtractYouTubeVideoId(string url)
    {
        if (!UrlNormalizer.TryParseHttpUrl(url, out var uri)
            || PlatformDetector.DetectPlatform(url) != Platform.YouTube)
        {
            return null;
        }

        string? candidate = null;
        var host = uri.IdnHost;

        if (host.Equals("youtu.be", StringComparison.OrdinalIgnoreCase)
            || host.EndsWith(".youtu.be", StringComparison.OrdinalIgnoreCase))
        {
            candidate = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        }
        else
        {
            var segments = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length >= 2
                && (segments[0].Equals("shorts", StringComparison.OrdinalIgnoreCase)
                    || segments[0].Equals("embed", StringComparison.OrdinalIgnoreCase)
                    || segments[0].Equals("live", StringComparison.OrdinalIgnoreCase)))
            {
                candidate = segments[1];
            }
            else
            {
                candidate = GetQueryParameter(uri.Query, "v");
            }
        }

        return candidate is not null && YouTubeIdPattern.IsMatch(candidate)
            ? candidate
            : null;
    }

    private static string? GetQueryParameter(string query, string name)
    {
        foreach (var pair in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length == 2
                && Uri.UnescapeDataString(parts[0]).Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return Uri.UnescapeDataString(parts[1]);
            }
        }

        return null;
    }
}
