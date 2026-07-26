using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.Auth;

/// <summary>
/// Payload sent from the Razor Client after Google OAuth2 callback.
/// The API validates this token with Google before trusting any identity data.
/// </summary>
public class GoogleLoginDto
{
    [Required(ErrorMessage = "Google access token is required.")]
    [MaxLength(4096, ErrorMessage = "Google access token is invalid.")]
    public string AccessToken { get; set; } = string.Empty;
}
