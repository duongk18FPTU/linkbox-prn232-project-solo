using System.Reflection;
using LinkBoxRazorPagesClient.Middleware;
using LinkBoxRazorPagesClient.Pages.Auth;
using LinkBoxRazorPagesClient.Services;
using LinkBoxWebAPI.Controllers;
using LinkBoxWebAPI.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.RateLimiting;

namespace LinkBox.Tests;

public class SecurityHardeningTests
{
    [Fact]
    public void AuthenticationEndpoints_UseAuthenticationRateLimitPolicy()
    {
        AssertRateLimitPolicy(
            typeof(AuthController),
            nameof(AuthController.Register),
            ApiRateLimitPolicies.Authentication);
        AssertRateLimitPolicy(
            typeof(AuthController),
            nameof(AuthController.Login),
            ApiRateLimitPolicies.Authentication);
        AssertRateLimitPolicy(
            typeof(AuthController),
            nameof(AuthController.GoogleLogin),
            ApiRateLimitPolicies.Authentication);
    }

    [Theory]
    [InlineData(typeof(LinkController))]
    [InlineData(typeof(CategoryController))]
    [InlineData(typeof(DiscoverController))]
    [InlineData(typeof(SharedBoxController))]
    [InlineData(typeof(BookmarkletController))]
    public void InteractiveMutationEndpoints_UseInteractionRateLimitPolicy(
        Type controllerType)
    {
        var mutationMethods = controllerType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(IsMutationAction)
            .ToList();

        Assert.NotEmpty(mutationMethods);
        foreach (var method in mutationMethods)
        {
            var attribute = method.GetCustomAttribute<EnableRateLimitingAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal(
                ApiRateLimitPolicies.Interaction,
                attribute!.PolicyName);
        }
    }

    [Theory]
    [InlineData("/", "/")]
    [InlineData("/MyLinks?filter=recent", "/MyLinks?filter=recent")]
    [InlineData("~/Categories", "~/Categories")]
    [InlineData(" https://malicious.example/steal ", null)]
    [InlineData("//malicious.example/steal", null)]
    [InlineData("/\\malicious.example/steal", null)]
    [InlineData("\\\\malicious.example\\steal", null)]
    [InlineData("javascript:alert(1)", null)]
    [InlineData("~//malicious.example/steal", null)]
    public void LocalUrlSanitizer_AllowsOnlyApplicationLocalUrls(
        string value,
        string? expected)
    {
        Assert.Equal(expected, LocalUrlSanitizer.Sanitize(value));
    }

    [Fact]
    public async Task SecurityHeaders_AddNonceBasedCspAndClickjackingProtection()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var middleware = new SecurityHeadersMiddleware(async httpContext =>
        {
            await httpContext.Response.StartAsync();
        });

        await middleware.InvokeAsync(context);

        var nonce = Assert.IsType<string>(
            context.Items[SecurityHeadersMiddleware.CspNonceItemKey]);
        Assert.False(string.IsNullOrWhiteSpace(nonce));

        var csp = context.Response.Headers.ContentSecurityPolicy.ToString();
        Assert.Contains($"'nonce-{nonce}'", csp, StringComparison.Ordinal);
        Assert.Contains("object-src 'none'", csp, StringComparison.Ordinal);
        Assert.Contains("frame-ancestors 'none'", csp, StringComparison.Ordinal);
        Assert.DoesNotContain(
            "script-src 'self' 'unsafe-inline'",
            csp,
            StringComparison.Ordinal);
        Assert.Equal("DENY", context.Response.Headers.XFrameOptions.ToString());
        Assert.Equal(
            "nosniff",
            context.Response.Headers.XContentTypeOptions.ToString());
    }

    [Fact]
    public void LogoutGet_DoesNotChangeAuthenticationState()
    {
        var result = new LogoutModel().OnGet();

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/Index", redirect.PageName);
    }

    private static bool IsMutationAction(MethodInfo method)
    {
        return method.GetCustomAttributes(inherit: true)
            .OfType<HttpMethodAttribute>()
            .SelectMany(attribute => attribute.HttpMethods)
            .Any(httpMethod =>
                string.Equals(httpMethod, HttpMethods.Post, StringComparison.Ordinal)
                || string.Equals(httpMethod, HttpMethods.Put, StringComparison.Ordinal)
                || string.Equals(httpMethod, HttpMethods.Patch, StringComparison.Ordinal)
                || string.Equals(httpMethod, HttpMethods.Delete, StringComparison.Ordinal));
    }

    private static void AssertRateLimitPolicy(
        Type controllerType,
        string methodName,
        string expectedPolicy)
    {
        var method = controllerType.GetMethod(methodName);
        Assert.NotNull(method);

        var attribute = method!.GetCustomAttribute<EnableRateLimitingAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal(expectedPolicy, attribute!.PolicyName);
    }
}
