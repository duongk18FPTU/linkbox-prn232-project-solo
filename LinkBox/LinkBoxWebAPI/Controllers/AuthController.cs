using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Controllers;
using LinkBoxWebAPI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LinkBoxWebAPI.Controllers;

public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new user account.
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiRateLimitPolicies.Authentication)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerDto)
    {
        var (success, errorMessage) = await _authService.RegisterAsync(registerDto);
        if (!success)
        {
            return BadRequest(new { success = false, message = errorMessage });
        }

        return Ok(new { success = true, message = "Registration successful. Please log in." });
    }

    /// <summary>
    /// Login with email and password. Returns a JWT token on success.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiRateLimitPolicies.Authentication)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);
        if (result == null)
        {
            // Same message regardless of whether email exists (prevent user enumeration)
            return Unauthorized(new { success = false, message = "Invalid credentials. Please check your email and password." });
        }

        return OkResponse(result, "Login successful.");
    }

    /// <summary>
    /// Get the profile of the currently authenticated user.
    /// </summary>
    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetProfile()
    {
        var userId = CurrentUserId;
        var profile = await _authService.GetProfileAsync(userId);
        if (profile == null)
        {
            return NotFound(new { success = false, message = "User not found." });
        }

        return OkResponse(profile, "Profile retrieved successfully.");
    }

    /// <summary>
    /// Find-or-create a user from a Google OAuth2 identity.
    /// Called by the Razor Client after the Google callback returns.
    /// </summary>
    [HttpPost("google")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiRateLimitPolicies.Authentication)]
    public async Task<IActionResult> GoogleLogin(
        [FromBody] GoogleLoginDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { success = false, message = "Invalid payload." });
        }

        var result = await _authService.GoogleLoginAsync(dto, cancellationToken);
        return OkResponse(result, "Google sign-in successful.");
    }
}
