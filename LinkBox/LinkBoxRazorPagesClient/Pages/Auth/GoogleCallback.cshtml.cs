using LinkBox.BusinessObjects.DTOs.Auth;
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
    private readonly AuthApiService _authApiService;

    public GoogleCallbackModel(AuthApiService authApiService)
    {
        _authApiService = authApiService;
    }

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
    {
        var result = await HttpContext.AuthenticateAsync("LinkBox.External");

        if (!result.Succeeded || result.Principal is null)
        {
            ErrorMessage = "Google authentication failed. Please try again.";
            return Page();
        }

        var accessToken = result.Properties?.GetTokenValue("access_token");
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            ErrorMessage = "Google did not return a verifiable access token.";
            await HttpContext.SignOutAsync("LinkBox.External");
            return Page();
        }

        var (success, authResponse, error) =
            await _authApiService.GoogleLoginAsync(
                new GoogleLoginDto { AccessToken = accessToken },
                HttpContext.RequestAborted);
        await HttpContext.SignOutAsync("LinkBox.External");

        if (!success || authResponse is null)
        {
            ErrorMessage = error ?? "Google sign-in failed. Please try again.";
            return Page();
        }

        await AuthApiService.SignInWithCookieAsync(
            HttpContext,
            authResponse,
            isPersistent: true);
        TempData.Remove("ErrorMessage");

        var safeReturnUrl = LocalUrlSanitizer.Sanitize(returnUrl);
        if (safeReturnUrl is not null)
        {
            return LocalRedirect(safeReturnUrl);
        }

        return RedirectToPage("/Index");
    }
}
