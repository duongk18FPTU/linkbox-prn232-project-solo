using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.SharedBox;

public class SharedBoxInviteDto
{
    [Required(ErrorMessage = "Member email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [MaxLength(255, ErrorMessage = "Email must not exceed 255 characters.")]
    public string Email { get; set; } = string.Empty;
}
