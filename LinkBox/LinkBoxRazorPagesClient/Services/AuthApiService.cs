using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBox.BusinessObjects.DTOs.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace LinkBoxRazorPagesClient.Services;

public class AuthApiService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Calls POST /api/auth/login and returns the token response on success.
    /// </summary>
    public async Task<(bool Success, AuthResponseDto? Data, string? Error)> LoginAsync(LoginRequestDto loginDto)
    {
        var client = _httpClientFactory.CreateClient("LinkBoxApi");
        var response = await client.PostAsJsonAsync("api/auth/login", loginDto);
        var body = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            var result = JsonSerializer.Deserialize<ApiResponse<AuthResponseDto>>(body, JsonOptions);
            return (true, result?.Data, null);
        }

        // Try to extract error message from JSON body
        try
        {
            var err = JsonSerializer.Deserialize<JsonElement>(body, JsonOptions);
            var msg = err.TryGetProperty("message", out var m) ? m.GetString() : "Login failed.";
            return (false, null, msg);
        }
        catch
        {
            return (false, null, "Login failed. Please try again.");
        }
    }

    /// <summary>
    /// Calls POST /api/auth/register.
    /// </summary>
    public async Task<(bool Success, string? Error)> RegisterAsync(RegisterRequestDto registerDto)
    {
        var client = _httpClientFactory.CreateClient("LinkBoxApi");
        var response = await client.PostAsJsonAsync("api/auth/register", registerDto);
        var body = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        try
        {
            var err = JsonSerializer.Deserialize<JsonElement>(body, JsonOptions);
            var msg = err.TryGetProperty("message", out var m) ? m.GetString() : "Registration failed.";
            return (false, msg);
        }
        catch
        {
            return (false, "Registration failed. Please try again.");
        }
    }

    public async Task<(bool Success, AuthResponseDto? Data, string? Error)> GoogleLoginAsync(
        GoogleLoginDto loginDto,
        CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient("LinkBoxApi");
        using var response = await client.PostAsJsonAsync(
            "api/auth/google",
            loginDto,
            cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            var result = JsonSerializer.Deserialize<ApiResponse<AuthResponseDto>>(
                body,
                JsonOptions);
            return result?.Data is null
                ? (false, null, "Google sign-in returned an invalid response.")
                : (true, result.Data, null);
        }

        return (false, null, ReadErrorMessage(body, "Google sign-in failed."));
    }

    /// <summary>
    /// Builds a ClaimsPrincipal from a login response and signs in via cookie.
    /// </summary>
    public static async Task SignInWithCookieAsync(HttpContext httpContext, AuthResponseDto authResponse, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, authResponse.UserId.ToString()),
            new(ClaimTypes.Email, authResponse.Email),
            new(ClaimTypes.Name, authResponse.Username),
            new("username", authResponse.Username),
            new(ClaimTypes.Role, authResponse.Role),
            // Store the raw JWT in a claim so DelegatingHandler can read it
            new("jwt_token", authResponse.Token)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = isPersistent,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
        };

        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static string ReadErrorMessage(string body, string fallback)
    {
        try
        {
            var error = JsonSerializer.Deserialize<JsonElement>(body, JsonOptions);
            return error.TryGetProperty("message", out var message)
                ? message.GetString() ?? fallback
                : fallback;
        }
        catch
        {
            return fallback;
        }
    }
}
