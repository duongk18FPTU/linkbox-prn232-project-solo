using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Link;

public class LinkUpdateDto
{
    [MaxLength(500)]
    public string? Title { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }

    public Visibility? Visibility { get; set; }

    public int? CategoryId { get; set; }

    public List<string>? Tags { get; set; }
}
