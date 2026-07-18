using System.Text.RegularExpressions;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.Services.Helpers;

public static class PlatformDetector
{
    public static Platform DetectPlatform(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return Platform.Other;

        url = url.ToLower().Trim();

        if (url.Contains("youtube.com") || url.Contains("youtu.be"))
        {
            return Platform.YouTube;
        }
        if (url.Contains("tiktok.com"))
        {
            return Platform.TikTok;
        }
        if (url.Contains("facebook.com") || url.Contains("fb.watch") || url.Contains("fb.com"))
        {
            return Platform.Facebook;
        }
        if (url.Contains("instagram.com"))
        {
            return Platform.Instagram;
        }

        return Platform.Other;
    }
}
