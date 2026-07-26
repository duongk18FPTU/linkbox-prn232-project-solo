using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LinkBoxRazorPagesClient.Services;

namespace LinkBoxRazorPagesClient.Pages.Auth;

/// <summary>
/// Triggers the Google OAuth2 authentication challenge.
/// </summary>
[AllowAnonymous]
public class GoogleLoginModel : PageModel
{
    private readonly IAuthenticationSchemeProvider _schemeProvider;

    public GoogleLoginModel(IAuthenticationSchemeProvider schemeProvider)
    {
        _schemeProvider = schemeProvider;
    }

    public Task<IActionResult> OnGetAsync(string? returnUrl = null)
    {
        return PerformChallengeAsync(returnUrl);
    }

    public Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        return PerformChallengeAsync(returnUrl);
    }

    private async Task<IActionResult> PerformChallengeAsync(string? returnUrl)
    {
        if (await _schemeProvider.GetSchemeAsync(
                GoogleDefaults.AuthenticationScheme) is null)
        {
            TempData["ErrorMessage"] =
                "Google sign-in is not configured. Use your username and password.";
            return RedirectToPage("/Auth/Login");
        }

        var safeReturnUrl = LocalUrlSanitizer.Sanitize(returnUrl);
        var redirectUrl = Url.Page(
                "/Auth/GoogleCallback",
                values: new { returnUrl = safeReturnUrl })
            ?? "/Auth/GoogleCallback";
        var properties = new AuthenticationProperties
        {
            RedirectUri = redirectUrl,
            IsPersistent = true
        };

        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }
}
