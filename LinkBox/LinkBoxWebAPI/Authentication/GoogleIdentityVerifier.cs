using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using LinkBox.Services.Interfaces;

namespace LinkBoxWebAPI.Authentication;

public sealed class GoogleIdentityVerifier : IGoogleIdentityVerifier
{
    private readonly HttpClient _httpClient;

    public GoogleIdentityVerifier(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<VerifiedGoogleIdentity?> VerifyAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return null;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "v1/userinfo");
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            accessToken.Trim());

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var profile = await response.Content.ReadFromJsonAsync<GoogleUserInfo>(
            cancellationToken: cancellationToken);
        if (profile is null
            || string.IsNullOrWhiteSpace(profile.Subject)
            || string.IsNullOrWhiteSpace(profile.Email)
            || profile.EmailVerified != true)
        {
            return null;
        }

        return new VerifiedGoogleIdentity(
            profile.Subject,
            profile.Email,
            profile.Name,
            NormalizeAvatarUrl(profile.Picture));
    }

    private static string? NormalizeAvatarUrl(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return uri.AbsoluteUri;
    }

    private sealed class GoogleUserInfo
    {
        [JsonPropertyName("sub")]
        public string? Subject { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("email_verified")]
        public bool? EmailVerified { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("picture")]
        public string? Picture { get; set; }
    }
}
