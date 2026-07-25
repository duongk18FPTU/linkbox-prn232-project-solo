using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.Auth;

public class LoginRequestDto
{
    [Required(ErrorMessage = "Username or Email is required.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}
