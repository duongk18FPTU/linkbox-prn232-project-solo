using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Link;

public class LinkCreateDto
{
    [Required]
    [MaxLength(2048)]
    public string Url { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Note { get; set; }

    public Visibility Visibility { get; set; } = Visibility.Private;

    public int? CategoryId { get; set; }

    public List<string>? Tags { get; set; }
}
