using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.SharedBox;

public class SharedBoxCreateDto
{
    [Required(ErrorMessage = "Shared box name is required.")]
    [MaxLength(200, ErrorMessage = "Shared box name must not exceed 200 characters.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    public string? Description { get; set; }
}
