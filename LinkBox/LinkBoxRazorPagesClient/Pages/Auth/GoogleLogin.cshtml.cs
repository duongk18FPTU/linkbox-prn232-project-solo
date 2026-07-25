using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Auth;

/// <summary>
/// Triggers the Google OAuth2 authentication challenge.
/// </summary>
[AllowAnonymous]
public class GoogleLoginModel : PageModel
{
    public IActionResult OnGet(string? returnUrl = null)
    {
        return PerformChallenge(returnUrl);
    }

    public IActionResult OnPost(string? returnUrl = null)
    {
        return PerformChallenge(returnUrl);
    }

    private IActionResult PerformChallenge(string? returnUrl)
    {
        var redirectUrl = Url.Page("/Auth/GoogleCallback", values: new { returnUrl }) ?? "/Auth/GoogleCallback";
        var properties = new AuthenticationProperties
        {
            RedirectUri = redirectUrl,
            IsPersistent = true
        };

        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }
}
