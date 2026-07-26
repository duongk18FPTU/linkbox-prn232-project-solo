using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Auth;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly AuthApiService _authApiService;

    public LoginModel(AuthApiService authApiService)
    {
        _authApiService = authApiService;
    }

    [BindProperty]
    public string? Username { get; set; }

    [BindProperty]
    public string? Password { get; set; }

    [BindProperty]
    public bool RememberMe { get; set; }

    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        ErrorMessage = TempData["ErrorMessage"] as string;
        TempData.Remove("ErrorMessage");
        ReturnUrl = LocalUrlSanitizer.Sanitize(ReturnUrl);

        if (User.Identity?.IsAuthenticated == true)
        {
            if (ReturnUrl is not null)
            {
                return LocalRedirect(ReturnUrl);
            }

            return RedirectToPage("/Index");
        }

        ModelState.Clear();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ReturnUrl = LocalUrlSanitizer.Sanitize(ReturnUrl);

        if (string.IsNullOrWhiteSpace(Username))
            ModelState.AddModelError("Username", "Username or email is required.");

        if (string.IsNullOrWhiteSpace(Password))
            ModelState.AddModelError("Password", "Password is required.");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var loginDto = new LoginRequestDto
        {
            Username = Username!,
            Password = Password!
        };

        var (success, authResponse, error) = await _authApiService.LoginAsync(loginDto);

        if (!success || authResponse == null)
        {
            ErrorMessage = error ?? "Invalid credentials. Please check your username/email and password.";
            return Page();
        }

        await AuthApiService.SignInWithCookieAsync(HttpContext, authResponse, RememberMe);
        TempData.Remove("ErrorMessage");

        if (ReturnUrl is not null)
        {
            return LocalRedirect(ReturnUrl);
        }

        return RedirectToPage("/Index");
    }

}
