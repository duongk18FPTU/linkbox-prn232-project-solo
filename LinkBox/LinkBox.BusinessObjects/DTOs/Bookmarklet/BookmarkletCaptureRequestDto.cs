using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.Validation;

namespace LinkBox.BusinessObjects.DTOs.Bookmarklet;

public class BookmarkletCaptureRequestDto
{
    [Required(ErrorMessage = "URL is required.")]
    [MaxLength(2048, ErrorMessage = "URL must not exceed 2048 characters.")]
    [HttpUrl]
    public string Url { get; set; } = string.Empty;
}
