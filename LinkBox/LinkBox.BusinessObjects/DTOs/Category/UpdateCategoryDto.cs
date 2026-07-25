using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.Category;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(200, ErrorMessage = "Category name must not exceed 200 characters.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    public string? Description { get; set; }
}
