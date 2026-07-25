using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.Enums;
using LinkBox.BusinessObjects.Validation;

namespace LinkBoxRazorPagesClient.Models;

public class LinkFormInput
{
    [Required(ErrorMessage = "URL is required.")]
    [MaxLength(2048, ErrorMessage = "URL must not exceed 2048 characters.")]
    [HttpUrl]
    [Display(Name = "URL")]
    public string Url { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(500, ErrorMessage = "Title must not exceed 500 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Note must not exceed 1000 characters.")]
    public string? Note { get; set; }

    [EnumDataType(typeof(Visibility), ErrorMessage = "Visibility is invalid.")]
    public Visibility Visibility { get; set; } = Visibility.Private;

    [Range(1, int.MaxValue, ErrorMessage = "Category is invalid.")]
    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [MaxLength(2020, ErrorMessage = "Tags input is too long.")]
    [Display(Name = "Tags")]
    public string? TagsText { get; set; }

    public List<string> ParseTags() =>
        (TagsText ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .ToList();
}
