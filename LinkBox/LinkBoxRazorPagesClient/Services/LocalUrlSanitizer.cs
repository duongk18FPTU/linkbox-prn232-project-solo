namespace LinkBoxRazorPagesClient.Services;

public static class LocalUrlSanitizer
{
    public static string? Sanitize(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl))
        {
            return null;
        }

        var value = returnUrl.Trim();
        if (value[0] == '/'
            && (value.Length == 1 || (value[1] != '/' && value[1] != '\\')))
        {
            return value;
        }

        if (value.Length > 1
            && value[0] == '~'
            && value[1] == '/'
            && (value.Length == 2 || (value[2] != '/' && value[2] != '\\')))
        {
            return value;
        }

        return null;
    }
}
