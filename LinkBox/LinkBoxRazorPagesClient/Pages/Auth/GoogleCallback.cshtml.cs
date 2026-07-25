using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Auth;

/// <summary>
/// Handles the OAuth2 callback from Google.
/// Google redirects here at /Auth/GoogleCallback after the user consents.
/// The page reads the external identity, calls the API to upsert the user,
/// then signs the user in with a local Cookie.
/// </summary>
[AllowAnonymous]
public class GoogleCallbackModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public GoogleCallbackModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
    {
        // 1 ── Read the external identity that ASP.NET Core cached after Google redirect
        var result = await HttpContext.AuthenticateAsync("Google");

        if (!result.Succeeded || result.Principal is null)
        {
            ErrorMessage = "Google authentication failed. Please try again.";
            return Page();
        }

        var claims = result.Principal.Claims.ToList();
        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value
                    ?? claims.FirstOrDefault(c => c.Type == "email")?.Value;
        var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value
                   ?? claims.FirstOrDefault(c => c.Type == "name")?.Value;
        var avatarUrl = claims.FirstOrDefault(c => c.Type == "urn:google:picture")?.Value
                        ?? claims.FirstOrDefault(c => c.Type == "picture")?.Value;

        if (string.IsNullOrWhiteSpace(email))
        {
            ErrorMessage = "Could not retrieve email from your Google account.";
            return Page();
        }

        // 2 ── Call WebAPI to upsert User (register-or-login via Google)
        var client = _httpClientFactory.CreateClient("LinkBoxApi");
        var payload = new { Email = email, Name = name, AvatarUrl = avatarUrl };
        var apiResponse = await client.PostAsJsonAsync("api/auth/google", payload);
        var body = await apiResponse.Content.ReadAsStringAsync();

        if (!apiResponse.IsSuccessStatusCode)
        {
            try
            {
                var err = JsonSerializer.Deserialize<JsonElement>(body, JsonOpts);
                ErrorMessage = err.TryGetProperty("message", out var m) ? m.GetString() : "Google sign-in failed via API.";
            }
            catch { ErrorMessage = "Google sign-in failed. Please try again."; }
            return Page();
        }

        var wrapped = JsonSerializer.Deserialize<ApiResponse<AuthResponseDto>>(body, JsonOpts);

        if (wrapped?.Data is null)
        {
            ErrorMessage = "Google sign-in failed. No token received from API.";
            return Page();
        }

        // 3 ── Sign in with local Cookie
        await AuthApiService.SignInWithCookieAsync(HttpContext, wrapped.Data, isPersistent: true);
        TempData.Remove("ErrorMessage");

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToPage("/Index");
    }
}
