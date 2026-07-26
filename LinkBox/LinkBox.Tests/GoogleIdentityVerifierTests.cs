using System.Net;
using System.Net.Http.Headers;
using System.Text;
using LinkBoxWebAPI.Authentication;

namespace LinkBox.Tests;

public class GoogleIdentityVerifierTests
{
    [Fact]
    public async Task VerifyAsync_VerifiedProfile_ReturnsTrustedIdentity()
    {
        AuthenticationHeaderValue? observedAuthorization = null;
        var handler = new StubHttpMessageHandler(request =>
        {
            observedAuthorization = request.Headers.Authorization;
            return JsonResponse(
                """
                {
                  "sub": "google-subject",
                  "email": "verified@linkbox.com",
                  "email_verified": true,
                  "name": "Verified Person",
                  "picture": "https://lh3.googleusercontent.com/avatar"
                }
                """);
        });
        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://openidconnect.googleapis.com/")
        };
        var verifier = new GoogleIdentityVerifier(client);

        var identity = await verifier.VerifyAsync("trusted-access-token");

        Assert.NotNull(identity);
        Assert.Equal("google-subject", identity!.Subject);
        Assert.Equal("verified@linkbox.com", identity.Email);
        Assert.Equal(
            "https://lh3.googleusercontent.com/avatar",
            identity.AvatarUrl);
        Assert.Equal("Bearer", observedAuthorization?.Scheme);
        Assert.Equal("trusted-access-token", observedAuthorization?.Parameter);
    }

    [Fact]
    public async Task VerifyAsync_UnverifiedEmail_ReturnsNull()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            """
            {
              "sub": "google-subject",
              "email": "unverified@linkbox.com",
              "email_verified": false
            }
            """));
        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://openidconnect.googleapis.com/")
        };
        var verifier = new GoogleIdentityVerifier(client);

        var identity = await verifier.VerifyAsync("unverified-token");

        Assert.Null(identity);
    }

    [Fact]
    public async Task VerifyAsync_InsecureAvatarUrl_DropsAvatar()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            """
            {
              "sub": "google-subject",
              "email": "verified@linkbox.com",
              "email_verified": true,
              "picture": "http://insecure.example/avatar"
            }
            """));
        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://openidconnect.googleapis.com/")
        };
        var verifier = new GoogleIdentityVerifier(client);

        var identity = await verifier.VerifyAsync("trusted-token");

        Assert.NotNull(identity);
        Assert.Null(identity!.AvatarUrl);
    }

    private static HttpResponseMessage JsonResponse(string json)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json")
        };
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

        public StubHttpMessageHandler(
            Func<HttpRequestMessage, HttpResponseMessage> handler)
        {
            _handler = handler;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_handler(request));
        }
    }
}
