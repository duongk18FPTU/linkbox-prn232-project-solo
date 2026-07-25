using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.Auth;

/// <summary>
/// Payload sent from the Razor Client after Google OAuth2 callback.
/// The API uses this to find-or-create a User in the database.
/// </summary>
public class GoogleLoginDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>Display name from Google profile.</summary>
    public string? Name { get; set; }

    /// <summary>Google profile picture URL.</summary>
    public string? AvatarUrl { get; set; }
}
