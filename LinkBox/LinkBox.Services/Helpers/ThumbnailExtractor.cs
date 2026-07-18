using System.Text.RegularExpressions;

namespace LinkBox.Services.Helpers;

public static class ThumbnailExtractor
{
    public static string? GetYouTubeThumbnail(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;

        var videoId = ExtractYouTubeVideoId(url);
        if (string.IsNullOrEmpty(videoId)) return null;

        // Return high quality thumbnail URL
        return $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg";
    }

    private static string? ExtractYouTubeVideoId(string url)
    {
        var youtubeRegex = new Regex(
            @"(?:youtube\.com\/(?:[^\/]+\/.+\/|(?:v|e(?:mbed)?)\/|.*[?&]v=)|youtu\.be\/)([^""&?\/\s]{11})",
            RegexOptions.IgnoreCase);

        var match = youtubeRegex.Match(url);
        return match.Success ? match.Groups[1].Value : null;
    }
}
