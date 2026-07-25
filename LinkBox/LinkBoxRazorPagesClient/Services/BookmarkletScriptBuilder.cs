using System.Text.Json;

namespace LinkBoxRazorPagesClient.Services;

public static class BookmarkletScriptBuilder
{
    public static string Build(string addLinkUrl)
    {
        if (!Uri.TryCreate(addLinkUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp
                && uri.Scheme != Uri.UriSchemeHttps)
            || string.IsNullOrWhiteSpace(uri.Host)
            || !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new ArgumentException(
                "The Add Link URL must be an absolute http or https URL.",
                nameof(addLinkUrl));
        }

        var separator = string.IsNullOrEmpty(uri.Query) ? "?" : "&";
        var captureTarget = JsonSerializer.Serialize(
            $"{uri.AbsoluteUri}{separator}url=");

        return "javascript:(()=>{" +
            $"const target={captureTarget};" +
            "window.location.assign(target+encodeURIComponent(window.location.href));" +
            "})();";
    }
}
