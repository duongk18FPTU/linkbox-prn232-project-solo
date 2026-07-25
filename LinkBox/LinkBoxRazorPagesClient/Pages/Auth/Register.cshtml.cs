using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Auth;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly AuthApiService _authApiService;

    public RegisterModel(AuthApiService authApiService)
    {
        _authApiService = authApiService;
    }

    [BindProperty]
    public string? Username { get; set; }

    [BindProperty]
    public string? Email { get; set; }

    [BindProperty]
    public string? Password { get; set; }

    [BindProperty]
    public string? ConfirmPassword { get; set; }

    public string? ErrorMessage { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Index");
        }
        ModelState.Clear();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Username))
            ModelState.AddModelError("Username", "Username is required.");

        if (string.IsNullOrWhiteSpace(Email))
            ModelState.AddModelError("Email", "Email is required.");

        if (string.IsNullOrWhiteSpace(Password))
            ModelState.AddModelError("Password", "Password is required.");

        if (string.IsNullOrWhiteSpace(ConfirmPassword))
            ModelState.AddModelError("ConfirmPassword", "Please confirm your password.");

        if (!string.IsNullOrWhiteSpace(Password) && Password != ConfirmPassword)
            ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var registerDto = new RegisterRequestDto
        {
            Username = Username!,
            Email = Email!,
            Password = Password!,
            ConfirmPassword = ConfirmPassword!
        };

        var (success, error) = await _authApiService.RegisterAsync(registerDto);

        if (!success)
        {
            ErrorMessage = error ?? "Registration failed. Please try again.";
            return Page();
        }

        TempData["SuccessMessage"] = "Account created successfully! Please sign in.";
        return RedirectToPage("/Auth/Login");
    }
}
