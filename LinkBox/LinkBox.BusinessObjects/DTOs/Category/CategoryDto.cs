using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.Category;

public class CategoryDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public int LinkCount { get; set; }

    public DateTime CreatedAt { get; set; }
}
